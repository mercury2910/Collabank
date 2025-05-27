import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, Optional, Inject } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_TimeOffServiceProxy, TSDB_TIME_OFF_ENTITY, UltilityServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_EmployeeServiceProxy, API_BASE_URL } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ActivatedRoute } from '@angular/router';
import { HttpClient, HttpRequest, HttpHeaders, HttpEventType, HttpResponse } from "@angular/common/http";
import { FileDownloadService } from "@shared/utils/file-download.service";
import * as moment from 'moment';

@Component({
    templateUrl: './time-off-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class TimeOffEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_TIME_OFF_ENTITY>, AfterViewInit {
    private injector: Injector;
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private timeOffService: TSDB_TimeOffServiceProxy,
        private employeeService: TSDB_EmployeeServiceProxy,
        private route: ActivatedRoute,
        private fileDownloadService: FileDownloadService,
        private httpClient: HttpClient,
        @Optional() @Inject(API_BASE_URL) baseUrl?: string
    ) {
        super(injector);
        this.injector = injector;
        this.linkUpload = baseUrl + this.linkUpload;
        this.linkDownload = baseUrl + this.linkDownload;
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('fileControl') fileControl: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_TIME_OFF_ENTITY = new TSDB_TIME_OFF_ENTITY();
    filterInput: TSDB_TIME_OFF_ENTITY;
    employeeItems: TSDB_EMPLOYEE_ENTITY[];
    isApproveFunct: boolean;
    linkUpload: string = '/api/File/UploadImages';
    linkDownload: string = '/api/File/GetImages';
    startTimeString: any;
    endTimeString: any;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('TimeOff', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('TimeOff', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getTimeOff();
                break;
            case EditPageState.viewDetail:
                this.appToolbar.setRole('TimeOff', false, false, false, false, false, false, true, false);
                this.appToolbar.setEnableForViewDetailPage();
                this.getTimeOff();
                break;
        }
        this.initCombobox();
        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    async initCombobox() {
        let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
        filterEmployee.maxResultCount = 10000;
        filterEmployee.skipCount = 0;
        filterEmployee.authStatus = "A";
        filterEmployee.recordStatus = "1";

        try {
            let employeeResponse = await this.employeeService.TSDB_EMPLOYEE_Search(filterEmployee).pipe(timeout(5000)).toPromise();
                
            if (employeeResponse.items) {
                this.employeeItems = employeeResponse.items;
                let allValue: any = {
                    id: '',
                    employeeName: this.l('All'),
                };
                this.employeeItems.unshift(allValue);
                console.log("this.employeeItems", this.employeeItems);
            } else this.employeeItems = [];
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }
    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getTimeOff() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
                this.startTimeString = this.inputModel.startTime.toISOString().slice(0, 16);
                this.endTimeString = this.inputModel.endTime.toISOString().slice(0, 16);
            }
            else {
                this.timeOffService.TSDB_TIME_OFF_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
                    this.inputModel = response;
                    if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                        this.appToolbar.setButtonApproveEnable(false);
                    }
                    this.startTimeString = this.inputModel.startTime.toISOString().slice(0, 16);
                    this.endTimeString = this.inputModel.endTime.toISOString().slice(0, 16);
                },
                error => {
                    this.showErrorMessage(error.message);
                });
            }
        });

        this.updateView();
    }

    async saveInput() {
        if (this.isApproveFunct == undefined) {
            this.showErrorMessage(this.l('PageLoadUndone'));
            return;
        }

        if ((this.editForm as any).form.invalid || !this.inputModel.employeeId) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }
        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (this.file) {
                this.httpClient = this.injector.get(HttpClient);
                
                // Tạo FormData để gửi file
                const formData: FormData = new FormData();
                formData.append('files', this.file, this.file.name);

                try {
                    const response: any = await this.httpClient.post(this.linkUpload, formData, { reportProgress: true }).toPromise();
                    // Kiểm tra nếu response có chứa result
                    if (response && response.result) {

                        try {
                            const responseGet: any = await this.httpClient.get(`${this.linkDownload}?publicIds=${response.result[0]}`).toPromise();
                            
                            if (responseGet && responseGet.result) {
                                console.log('Link file:', responseGet.result[0]);
                                this.inputModel.proofs = responseGet.result[0]; // Gán tên file vào proofs
                            } else {
                                console.error('Không tìm thấy link file.');
                            }
                        } catch (error) {
                            console.error('Lỗi khi lấy link file:', error);
                        }
                        console.log('Upload successful');
                    }
                } catch (error) {
                    console.error('Upload failed:', error); // Xử lý lỗi nếu có
                }

                console.log("test upload");
            }
            if (!this.inputModel.id) {
                this.timeOffService.TSDB_TIME_OFF_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.inputModel.id = response['id'];
                            // this.getTimeOff();
                            this.addNewSuccess();

                            if (this.isApproveFunct) {
                                this.timeOffService.TSDB_TIME_OFF_App(response['id'])
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                    },
                                    error => {
                                        this.showErrorMessage(error.message);
                                    });
                            }
                        }
                        this.inputModel = new TSDB_TIME_OFF_ENTITY();
                        this.inputModel.recordStatus = RecordStatusConsts.Active;
                        this.isShowError = false;
                        this.startTimeString = null;
                        this.endTimeString = null;
                        this.updateView();
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
            else {
                this.timeOffService.TSDB_TIME_OFF_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.timeOffService.TSDB_TIME_OFF_App(this.inputModel.id)
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                        else {
                                            this.inputModel.authStatus = AuthStatusConsts.Approve;
                                            this.appToolbar.setButtonApproveEnable(false);
                                        }
                                    },
                                    error => {
                                        this.showErrorMessage(error.message);
                                    });
                            }
                            else {
                                this.inputModel.authStatus = AuthStatusConsts.NotApprove;
                            }
                        }
                        this.updateView();
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
        }
    }

    goBack() {
        this.navigatePassParam('/app/admin/time-off', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_TIME_OFF_ENTITY): void {
    }
    onDelete(item: TSDB_TIME_OFF_ENTITY): void {
    }
    onApprove(item: TSDB_TIME_OFF_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.timeOffCode)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.timeOffService.TSDB_TIME_OFF_App(this.inputModel.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (!response['id']) {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.approveSuccess();
                                this.inputModel.authStatus = AuthStatusConsts.Approve;
                                this.appToolbar.setButtonApproveEnable(false);
                                this.updateView();
                            }
                        },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                }
            }
        );
    }

    onViewDetail(item: TSDB_TIME_OFF_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    onChangeEmployeeName(event){
        if (event) {
            this.inputModel.employeeId = +event.id;
            this.inputModel.employeeCode = event.employeeCode;
            this.inputModel.employeeName = event.employeeName;
            this.updateView();
        }
    }

    onChangeEndTime(event) {
        if (event) {
            this.inputModel.endTime = event;
            this.updateView();
        }
    }
    onChangeStartTime(event) {
        if (event) {
            this.inputModel.startTime = event;
            this.updateView();
        }
    }

    file: File;
    async onSelectFile(file: File) {
        if (file) {
            // this.inputModel.proofs = file.name;
            this.file = file;
            await this.fileUpload();
            this.updateView();
        }
    }

    async uploadFile(evt) {
        if (!evt.target.value) {
            return;
        }
        const allowedExtensions = ['.jpg', '.jpeg', '.png', '.pdf'];
        let fileExtension = evt.target.files[0].name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes('.' + fileExtension)) {
            this.inputModel.proofs = '';
            this.showErrorMessage("File không đúng định dạng");
            this.updateView();
            return;
        }
        this.file = evt.target.files[0];
        this.inputModel.proofs = this.file.name;
        this.updateView();
    }

    importFileFromServer() {
        this.fileControl.nativeElement.click();
    }

    getCookie(name) {
        var value = "; " + document.cookie;
        var parts = value.split("; " + name + "=");
        if (parts.length == 2) return parts.pop().split(";").shift();
    }

    async fileUpload() {
        if (!this.file) return;

        this.httpClient = this.injector.get(HttpClient);
        let scope = this;
        let tokenAuth = scope.getCookie('Abp.AuthToken');

        let headers = { 'Authorization': 'Bearer ' + tokenAuth, 'Accept': 'application/json, text/plain, */*', 'Access-Encoding': 'gzip, deflate', 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Methods': 'GET, POST, PATCH, PUT, DELETE, OPTIONS', 'Access-Control-Allow-Headers': 'Origin, Content-Type, X-Auth-Token' };

        const endpoint = scope.linkUpload;

        let fData = new FormData();
        fData.append("action", 'upload');
        fData.append("method", 'ajax');
        let files: File[] = [];
        files.push(this.file);
        for (var inn = 0; inn < files.length; inn++) {
            fData.append("files", files[inn]);
        }

        let h = new HttpHeaders();

        Object.keys(headers).forEach(k => {
            h.append(k, headers[k]);
        })

        try {

            let req = new HttpRequest('POST', endpoint, fData, { headers: h, reportProgress: true, });

            await this.httpClient.request(req).subscribe(event => {
                if (event instanceof HttpResponse) {
                    var result = { Result: event.body["result"].result, Message: event.body["result"].message };
                    if (result.Result == '-1') {
                        // this.showErrorMessage(result.Message);
                        this.showErrorMessage(this.l('ImportFileError'));
                        return;
                    }
                    this.publicIds = event.body["result"];
                    if (this.publicIds && this.publicIds.length > 0)
                        this.inputModel.proofs = this.publicIds[0];
                    this.showSuccessMessage(this.l('ImportFileSuccess'));
                    // sub.unsubscribe();
                }
            })

        } catch (err) {
        }
    }

    publicIds: string[] = [];
    downloadFile() {
        window.open(this.inputModel.proofs, '_blank');
        // let url = this.linkDownload;
        // for (let i = 0; i < this.publicIds.length; i++) {
        //     url += (i === 0 ? '?' : '&') + 'publicIds=' + this.publicIds[i];
        // }

        // let tokenAuth = this.getCookie('Abp.AuthToken');
        // let headers = { 'Authorization': 'Bearer ' + tokenAuth, 'Accept': 'application/json, text/plain, */*', 'Access-Encoding': 'gzip, deflate', 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Methods': 'GET, POST, PATCH, PUT, DELETE, OPTIONS', 'Access-Control-Allow-Headers': 'Origin, Content-Type, X-Auth-Token' };

        // let h = new HttpHeaders();
        // Object.keys(headers).forEach(k => {
        //     h.append(k, headers[k]);
        // })

        // this.httpClient = this.injector.get(HttpClient);
        // let reqDownload = new HttpRequest('GET', url, { headers: h, reportProgress: true, });
        // if (reqDownload) {
        //     this.httpClient.request(reqDownload).subscribe(event => {
        //         if (event instanceof HttpResponse) {
        //             this.fileDownloadService.downloadFiles(event.body["result"]);
        //         }
        //     });
        // }
    }
    
    onStartTimeChange(event) {
        if (event) {
            this.inputModel.startTime = event.target.value;
            this.startTimeString = event.target.value;
            this.updateView();
        }
    }
    onEndTimeChange(event) {
        if (event) {
            this.inputModel.endTime = event.target.value;
            this.endTimeString = event.target.value;
            this.updateView();
        }
    }
}
