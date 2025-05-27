import { Component, Injector, ViewChild, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, Inject, Optional } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_RequestServiceProxy, TSDB_REQUEST_ENTITY, UltilityServiceProxy, TSDB_ProcessServiceProxy, TSDB_PROCESS_ENTITY, TSDB_RequestTypeServiceProxy, TSDB_REQTYPE_ENTITY, TSDB_LocationServiceProxy, TSDB_LOCATION_ENTITY, AsposeServiceProxy, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY, TSDB_REQUEST_HISTORY_ENTITY, TSDB_ACTION_ENTITY, TSDB_ACTION_MODAL_ENTITY, API_BASE_URL, TSDB_CLUSTER_ENTITY, TSDB_ClusterServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import * as moment from 'moment';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';
import { HttpClient, HttpRequest, HttpHeaders, HttpResponse } from "@angular/common/http";
import { FileDownloadService } from "@shared/utils/file-download.service";

@Component({
    templateUrl: './request-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
    styleUrls: ['request-edit.component.css']
})
export class RequestEditComponent extends ListComponentBase<TSDB_REQUEST_HISTORY_ENTITY> implements OnInit, IUiAction<TSDB_REQUEST_HISTORY_ENTITY>, AfterViewInit {
    private injector: Injector;

    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private requestService: TSDB_RequestServiceProxy,
        private requestTypeService: TSDB_RequestTypeServiceProxy,
        private locationService: TSDB_LocationServiceProxy,
        private processService: TSDB_ProcessServiceProxy,
        private asposeService: AsposeServiceProxy,
        private tSDBEmployeeService: TSDB_EmployeeServiceProxy,
        private tSDBUnitService: TSDB_UnitServiceProxy,
        private clusterService: TSDB_ClusterServiceProxy,
        private route: ActivatedRoute,
        private httpClient: HttpClient,
        private fileDownloadService: FileDownloadService,
        @Optional() @Inject(API_BASE_URL) baseUrl?: string
    ) {
        super(injector);
        this.injector = injector;
        this.linkUpload = baseUrl + this.linkUpload;
        this.linkDownload = baseUrl + this.linkDownload;
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initCombobox();
        this.initIsApproveFunct();
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('reqTypeName') reqTypeName: Select2CustomComponent;
    @ViewChild('locationName') locationName: Select2CustomComponent;
    @ViewChild('fileControl') fileControl: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_REQUEST_ENTITY = new TSDB_REQUEST_ENTITY();
    filterInput: TSDB_REQUEST_HISTORY_ENTITY = new TSDB_REQUEST_HISTORY_ENTITY();
    filterSearch: TSDB_REQUEST_HISTORY_ENTITY = new TSDB_REQUEST_HISTORY_ENTITY();
    dataHistory: TSDB_REQUEST_HISTORY_ENTITY[] = [];
    isApproveFunct: boolean;
    currentTime = new Date().toISOString().slice(0, 16);
    linkUpload: string = '/api/File/UploadFiles';
    linkDownload: string = '/api/File/GetFiles';

    get disableInput(): boolean {
        if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.showDistribute = true;
            if (this.inputModel.isDistributed == '0' || (this.inputModel.isDistributed == '1' && this.inputModel.state == "Cần thay đổi thông tin")) {
                return false;
            } else {
                this.appToolbar.setButtonSaveEnable(false);
                return true;
            }
        }
        else return false;
    }

    isShowError = false;
    checkProcessInvalid = false;
    isShowErrorInput = false;
    isShowErrorTime = false;
    showAction = false;
    showDistribute = false;
    showAddProcess = true;

    requestTypes: TSDB_REQTYPE_ENTITY[];
    locationItems: TSDB_LOCATION_ENTITY[];
    unitItems: TSDB_UNIT_ENTITY[];
    clusterItems: TSDB_CLUSTER_ENTITY[];
    employeeItems: TSDB_EMPLOYEE_ENTITY[];
    execEmployeeItems: TSDB_EMPLOYEE_ENTITY[];
    execEmployeeArray: any[] = [];

    processes: TSDB_PROCESS_ENTITY[] = [];
    allChecked: boolean = false;
    checkeds: boolean[] = [];
    checkUpdate: boolean[] = [];
    disableTime: boolean[] = [];
    disableRequiredTime: boolean[] = [];
    execTime: string[] = [];
    requiredTime: string[] = [];
    receivingTimeString: any;
    actionList: string[] = [];
    showActionList: boolean[] = [];

    execAreaItems: any[] = [{ id: 'Trong tỉnh', areaName: "Trong tỉnh" }, { id: 'Ngoài tỉnh', areaName: "Ngoài tỉnh" }];

    checkViewHistory: boolean = false;
    callFilter: boolean = true;
    reqTypeNameList: string[] = [];
    idx: number = 0;
    statusBoxList: number[] = [];
    currentIndexArray: number[] = [];

    ngOnInit(): void {
        this.appToolbar.setRole('Request', false, false, true, false, false, false, false, false);
        this.appToolbar.setEnableForEditPage();
        this.getRequest();
        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    async initCombobox() {
        let filterReqType = new TSDB_REQTYPE_ENTITY();
        filterReqType.maxResultCount = 10000;
        filterReqType.skipCount = 0;
        filterReqType.authStatus = "A";
        filterReqType.recordStatus = "1";

        let filterLocation = new TSDB_LOCATION_ENTITY();
        filterLocation.maxResultCount = 10000;
        filterLocation.skipCount = 0;
        filterLocation.authStatus = "A";
        filterLocation.recordStatus = "1";

        let filterUnit = new TSDB_UNIT_ENTITY();
        filterUnit.maxResultCount = 10000;
        filterUnit.skipCount = 0;
        filterUnit.authStatus = "A";
        filterUnit.recordStatus = "1";

        let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
        filterEmployee.maxResultCount = 10000;
        filterEmployee.skipCount = 0;
        filterEmployee.authStatus = "A";
        filterEmployee.recordStatus = "1";

        let filterCluster = new TSDB_CLUSTER_ENTITY();
        filterCluster.maxResultCount = 10000;
        filterCluster.skipCount = 0;
        filterCluster.authStatus = "A";
        filterCluster.recordStatus = "1";

        let filterProcess = new TSDB_PROCESS_ENTITY();
        filterProcess.maxResultCount = 10000;
        filterProcess.skipCount = 0;
        filterProcess.reqId = +this.inputModel.id;

        try {
            let reqTypeObservable = this.requestTypeService.TSDB_REQTYPE_Search(filterReqType);
            let locationObservable = this.locationService.TSDB_LOCATION_Search(filterLocation);
            let unitObservable = this.tSDBUnitService.TSDB_UNIT_Search(filterUnit);
            let employeeObservable = this.tSDBEmployeeService.TSDB_EMPLOYEE_Search(filterEmployee);
            let clusterObservable = this.clusterService.TSDB_CLUSTER_Search(filterCluster);
            let processObservable = this.processService.TSDB_PROCESS_Search(filterProcess);
            let [reqTypeResponse, locationResponse, unitResponse, employeeResponse, clusterResponse, processResponse] = await forkJoin([reqTypeObservable, locationObservable, unitObservable, employeeObservable, clusterObservable, processObservable]).pipe(timeout(5000)).toPromise();

            if (reqTypeResponse.items) {
                this.requestTypes = reqTypeResponse.items;
            } else this.requestTypes = [];

            if (locationResponse.items) {
                this.locationItems = locationResponse.items;
            } else this.locationItems = [];

            if (unitResponse.items) {
                this.unitItems = unitResponse.items;
            } else this.unitItems = [];

            if (employeeResponse.items) {
                this.employeeItems = employeeResponse.items;
            } else this.employeeItems = [];

            if (clusterResponse.items) {
                this.clusterItems = clusterResponse.items;
            } else this.clusterItems = [];

            if (processResponse.items) {
                let response = processResponse.items.filter(x => x.recordStatus == "1");
                this.processes = response;
                this.inputModel.processes = response;
                if (this.processes) {
                    for (let i = 0; i < this.processes.length; i++) {
                        this.checkeds.push(false);
                        this.checkUpdate.push(false);
                        this.disableTime.push(false);
                        this.disableRequiredTime.push(false);
                        if (this.processes[i].execTime) {
                            this.execTime.push(this.processes[i].execTime.toISOString().slice(0, 16));
                        }
                        else this.execTime.push('');
                        if (this.processes[i].requiredCompletionTime) {
                            this.requiredTime.push(this.processes[i].requiredCompletionTime.toISOString().slice(0, 16));
                        }
                        else this.requiredTime.push('');
                        if (this.processes[i].state == "Đang thực hiện") {
                            this.showAction = true;
                        }
                        else this.showAction = false;

                        let employee = this.employeeItems.filter(x => x.id == this.processes[i].execEmployeeId);
                        this.execEmployeeArray.push(employee);

                        this.reqTypeNameList.push(this.processes[i].reqTypeName);
                        if (this.processes[i].actionName) {
                            this.actionList.push(this.processes[i].actionName);
                        } else this.actionList.push('');

                        if (this.processes[i].state && this.processes[i].state == "Đang thực hiện") {
                            this.showActionList.push(true);
                        } else this.showActionList.push(false);

                        if (this.processes[i].isDistributed) {
                            if (this.processes[i].isCompleted) {
                                if (this.processes[i].isExpired) {
                                    this.statusBoxList.push(1);
                                } else {
                                    this.statusBoxList.push(2);
                                }
                            } else {
                                if (this.processes[i].isExpired) {
                                    this.statusBoxList.push(3);
                                } else {
                                    this.statusBoxList.push(4);
                                }
                            }
                        } else {
                            this.statusBoxList.push(0);
                        }
                    }
                    if (this.reqTypeNameList) {
                        this.reqTypeNameList.push("Tất cả");
                    }
                }
            } else this.processes = [];

            if (this.inputModel.state == "Đã từ chối") {
                this.showActionList = this.showActionList.map(() => false);
            }
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }

    checkFile: string = '';
    getRequest() {
        // this.route.queryParams.subscribe(params => {
        //     if (params['item']) {
        //         this.inputModel = JSON.parse(params['item']);
        //         if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
        //             this.appToolbar.setButtonApproveEnable(false);
        //         }
        //         this.receivingTimeString = this.inputModel.receivingTime.toISOString().slice(0, 16);

        //         if (this.inputModel.attachedFileId) {
        //             this.publicIds.push(this.inputModel.attachedFileId);
        //             this.checkFile = this.inputModel.attachedFileId;
        //         }

        //         if (this.inputModel.authStatus != AuthStatusConsts.Approve) {
        //             this.showAddProcess = true;
        //         } else {
        //             if (!this.inputModel.isCompleted || !this.inputModel.isExpired) {
        //                 this.showAddProcess = true;
        //             }
        //             else this.showAddProcess = false;
        //         }
        //     }
        //     else {
        //         this.requestService.TSDB_REQUEST_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
        //             this.inputModel = response;
        //             if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
        //                 this.appToolbar.setButtonApproveEnable(false);
        //             }
        //             this.processes = this.inputModel.processes;
        //             this.receivingTimeString = this.inputModel.receivingTime.toISOString().slice(0, 16);

        //             if (this.inputModel.attachedFileId) {
        //                 this.publicIds.push(this.inputModel.attachedFileId);
        //                 this.checkFile = this.inputModel.attachedFileId;
        //             }

        //             if (this.inputModel.authStatus != AuthStatusConsts.Approve) {
        //                 this.showAddProcess = true;
        //             } else {
        //                 if (!this.inputModel.isCompleted || !this.inputModel.isExpired) {
        //                     this.showAddProcess = true;
        //                 }
        //                 else this.showAddProcess = false;
        //             }
        //         },
        //             error => {
        //                 this.showErrorMessage(error.message);
        //             });
        //     }
        // });

        this.requestService.TSDB_REQUEST_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
            this.inputModel = response;
            if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                this.appToolbar.setButtonApproveEnable(false);
            }
            this.processes = this.inputModel.processes;
            this.receivingTimeString = this.inputModel.receivingTime.toISOString().slice(0, 16);

            if (this.inputModel.attachedFileId) {
                this.publicIds.push(this.inputModel.attachedFileId);
                this.checkFile = this.inputModel.attachedFileId;
            }

            if (this.inputModel.authStatus != AuthStatusConsts.Approve) {
                this.showAddProcess = true;
            } else {
                if (!this.inputModel.isCompleted || !this.inputModel.isExpired) {
                    this.showAddProcess = true;
                }
                else this.showAddProcess = false;
            }
        },
            error => {
                this.showErrorMessage(error.message);
            });
    }

    async saveInput() {
        if (this.isApproveFunct == undefined) {
            this.showErrorMessage(this.l('PageLoadUndone'));
            return;
        }

        if (!this.inputModel.reqCode || !this.inputModel.customer || !this.inputModel.receivingTime || !this.inputModel.execUnitId || !this.inputModel.reqUnitId || !this.inputModel.recordManagerId || !this.inputModel.execArea) {
            this.isShowErrorInput = true;
        }
        else this.isShowErrorInput = false;

        if (this.processes.length > 0) {
            for (let i = 0; i < this.processes.length; i++) {
                if (!this.processes[i].reqTypeId) {
                    this.checkProcessInvalid = true;
                    break;
                }
                else this.checkProcessInvalid = false;
            }
        }

        if (this.isShowErrorInput || this.checkProcessInvalid) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        this.saving = true;
        this.inputModel.makerId = this.appSession.user.userName;

        for (let i = 0; i < this.processes.length; i++) {
            this.processes[i].recordStatus = RecordStatusConsts.Active;
        }

        let listUpdate = new Array<TSDB_PROCESS_ENTITY>();
        let listIns = new Array<TSDB_PROCESS_ENTITY>();

        for (let i = 0; i < this.checkUpdate.length; i++) {
            if (this.checkUpdate[i]) {
                if (this.processes[i].id) {
                    this.processes[i].reqId = +this.inputModel.id;
                    listUpdate.push(this.processes[i]);
                }
                else {
                    this.processes[i].reqId = +this.inputModel.id;
                    listIns.push(this.processes[i]);
                }
            }
        }

        if (listUpdate.length > 0) {
            this.processService.TSDB_PROCESS_Upd(listUpdate).pipe(timeout(5000)).subscribe(response => {
                if (response['result'] != "0") {
                    this.showErrorMessage(response['errorDesc']);
                    this.updateView();
                    return;
                }
            },
                error => {
                    this.showErrorMessage(error.message);
                });
        }

        if (listIns.length > 0) {
            this.processService.TSDB_PROCESS_Ins(listIns).pipe(timeout(5000)).subscribe(response => {
                if (response['result'] == '-1') {
                    this.showErrorMessage(response['errorDesc']);
                    this.updateView();
                    return;
                }
            },
                error => {
                    this.showErrorMessage(error.message);
                });
        }

        if (this.file && this.checkFile != this.inputModel.attachedFileId) {
            this.httpClient = this.injector.get(HttpClient);
            // let scope = this;
            // let tokenAuth = scope.getCookie('Abp.AuthToken');

            // let headers = { 'Authorization': 'Bearer ' + tokenAuth, 'Accept': 'application/json, text/plain, */*', 'Access-Encoding': 'gzip, deflate', 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Methods': 'GET, POST, PATCH, PUT, DELETE, OPTIONS', 'Access-Control-Allow-Headers': 'Origin, Content-Type, X-Auth-Token' };

            // const endpoint = scope.linkUpload;

            // let fData = new FormData();
            // fData.append("action", 'upload');
            // fData.append("method", 'ajax');
            // let files: File[] = [];
            // files.push(this.file);
            // for (var inn = 0; inn < files.length; inn++) {
            //     fData.append("files", files[inn]);
            // }

            // let h = new HttpHeaders();

            // Object.keys(headers).forEach(k => {
            //     h.append(k, headers[k]);
            // })

            const formData: FormData = new FormData();
            formData.append('files', this.file, this.file.name);

            try {

                const req = await this.httpClient.post(this.linkUpload, formData, { reportProgress: true }).toPromise();

                if (req && req['result'] && req['result'].length > 0) {
                    this.publicIds = req['result'];
                    if (this.publicIds && this.publicIds.length > 0) {
                        this.inputModel.attachedFileId = this.publicIds[0];

                        this.requestService.TSDB_REQUEST_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                            .subscribe((response) => {
                                if (!response['id']) {
                                    this.showErrorMessage(response.errorDesc);
                                }
                                else {
                                    this.updateSuccess();
                                    if (!this.isApproveFunct) {
                                        this.requestService.TSDB_REQUEST_App(this.inputModel.id)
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
                    } else {
                        this.showErrorMessage(this.l('ImportFileError'));
                        return;
                    }
                } else {
                    this.showErrorMessage(this.l('ImportFileError'));
                    return;
                }
            } catch (err) {
                this.showErrorMessage(this.l('ImportFileError'));
                return;
            }
        }
        else {
            this.requestService.TSDB_REQUEST_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                .subscribe((response) => {
                    if (!response['id']) {
                        this.showErrorMessage(response.errorDesc);
                    }
                    else {
                        this.updateSuccess();
                        if (!this.isApproveFunct) {
                            this.requestService.TSDB_REQUEST_App(this.inputModel.id)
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

    goBack() {
        this.navigatePassParam('/app/admin/request', null, undefined);
    }

    onAdd(): void {
    }

    onUpdate(item: TSDB_REQUEST_HISTORY_ENTITY): void {
    }

    onDelete(item: TSDB_REQUEST_HISTORY_ENTITY): void {
    }

    onApprove(item: TSDB_REQUEST_HISTORY_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        // var currentUserName = this.appSession.user.userName;
        // if (currentUserName == this.inputModel.makerId) {
        //     this.showErrorMessage(this.l('ApproveFailed'));
        //     return;
        // }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.reqCode)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.requestService.TSDB_REQUEST_App(this.inputModel.id)
                        .pipe(finalize(() => { this.saving = false; }))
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
                        });
                }
            }
        );
    }

    onViewDetail(item: TSDB_REQUEST_HISTORY_ENTITY): void {
    }

    onSave(): void {
        // this.updateProcess();
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    addProcess() {
        let process = new TSDB_PROCESS_ENTITY();
        this.checkeds.push(false);
        this.checkUpdate.push(false);
        this.disableTime.push(false);
        this.disableRequiredTime.push(false);
        this.execTime.push('');
        this.requiredTime.push('');
        this.processes.push(TSDB_PROCESS_ENTITY.fromJS(process));
        this.execEmployeeArray.push([]);
        this.updateView();
        // this.reloadPage();
    }

    deleteProcess() {
        if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
            let listDelete = new Array<number>();
            let listCancel = new Array<number>();

            for (let i = 0; i < this.processes.length; i++) {
                if (this.checkeds[i] && this.processes[i].id) {
                    if (this.processes[i].isDistributed == '1') {
                        listCancel.push(+this.processes[i].id);
                        this.checkeds[i] = false;
                    } else {
                        if (this.processes[i].isExpired == '0' && this.processes[i].isExpired == '0') {
                            listDelete.push(+this.processes[i].id);
                        } else this.checkeds[i] = false;
                    }
                }
            }

            if (listCancel && listCancel.length > 0) {
                this.processService.TSDB_PROCESS_CancelDistribute(listCancel).pipe(timeout(5000)).subscribe(response => {
                    if (response['result'] != '0') {
                        this.showErrorMessage(response['errorDesc']);
                        this.updateView();
                        return;
                    }
                    else {
                        for (let i = 0; i < listCancel.length; i++) {
                            this.processes[listCancel[i]].recordStatus = '0';
                        }
                        this.processes = this.processes.filter(x => x.recordStatus != '0');
                        this.showSuccessMessage("Hủy điều phối thành công");
                    }
                },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }

            if (listDelete && listDelete.length > 0) {
                this.processService.TSDB_PROCESS_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
                    if (response['result'] != '0') {
                        this.showErrorMessage(response['errorDesc']);
                        this.updateView();
                        return;
                    }
                    else this.showSuccessMessage("Xóa thành công");
                },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }

            let checkedProcesses = this.processes.filter((_, index) => !this.checkeds[index]);
            this.processes = checkedProcesses;
            let checkUpdatePtocesses = this.checkUpdate.filter((_, index) => !this.checkeds[index]);
            this.checkUpdate = checkUpdatePtocesses;
            let disableTimeProcesses = this.disableTime.filter((_, index) => !this.checkeds[index]);
            this.disableTime = disableTimeProcesses;
            let disableRequiredTimeProcesses = this.disableRequiredTime.filter((_, index) => !this.checkeds[index]);
            this.disableRequiredTime = disableRequiredTimeProcesses;
            let execTimeProcesses = this.execTime.filter((_, index) => !this.checkeds[index]);
            this.execTime = execTimeProcesses;
            let requiredTimeProcesses = this.requiredTime.filter((_, index) => !this.checkeds[index]);
            this.requiredTime = requiredTimeProcesses;
            let employeeArray = this.execEmployeeArray.filter((_, index) => !this.checkeds[index]);
            this.execEmployeeArray = employeeArray;
            let filteredCheckeds = this.checkeds.filter(value => !value);
            this.checkeds = filteredCheckeds;
        }
        else {
            let listDelete = new Array<number>();
            if (this.allChecked) {
                for (let i = 0; i < this.processes.length; i++) {
                    if (this.processes[i].id) {
                        listDelete.push(+this.processes[i].id);
                    }
                }

                if (listDelete && listDelete.length > 0) {
                    this.processService.TSDB_PROCESS_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
                        if (response['result'] != '0') {
                            this.showErrorMessage(response['errorDesc']);
                            this.updateView();
                            return;
                        }
                    },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                }

                this.processes = [];
                this.checkeds = [];
                this.checkUpdate = [];
                this.disableTime = [];
                this.disableRequiredTime = [];
                this.execTime = [];
                this.requiredTime = [];
                this.allChecked = false;
                this.updateView();
                return;
            }

            for (let i = 0; i < this.processes.length; i++) {
                if (this.checkeds[i] && this.processes[i].id) {
                    listDelete.push(+this.processes[i].id);
                }
            }

            if (listDelete && listDelete.length > 0) {
                this.processService.TSDB_PROCESS_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
                    if (response['result'] != '0') {
                        this.showErrorMessage(response['errorDesc']);
                        this.updateView();
                        return;
                    }
                },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }

            let checkedProcesses = this.processes.filter((_, index) => !this.checkeds[index]);
            this.processes = checkedProcesses;
            let checkUpdatePtocesses = this.checkUpdate.filter((_, index) => !this.checkeds[index]);
            this.checkUpdate = checkUpdatePtocesses;
            let disableTimeProcesses = this.disableTime.filter((_, index) => !this.checkeds[index]);
            this.disableTime = disableTimeProcesses;
            let disableRequiredTimeProcesses = this.disableRequiredTime.filter((_, index) => !this.checkeds[index]);
            this.disableRequiredTime = disableRequiredTimeProcesses;
            let execTimeProcesses = this.execTime.filter((_, index) => !this.checkeds[index]);
            this.execTime = execTimeProcesses;
            let requiredTimeProcesses = this.requiredTime.filter((_, index) => !this.checkeds[index]);
            this.requiredTime = requiredTimeProcesses;
            let employeeArray = this.execEmployeeArray.filter((_, index) => !this.checkeds[index]);
            this.execEmployeeArray = employeeArray;
            let filteredCheckeds = this.checkeds.filter(value => !value);
            this.checkeds = filteredCheckeds;
        }

        this.updateView();
        // this.reloadPage();
    }

    onCheckedChange(event, index) {
        if (event) {
            this.checkeds[index] = event.target.checked;
            this.updateView();
        }
    }

    onAllCheckedChange(event) {
        if (event) {
            this.allChecked = event;
            this.checkeds = this.checkeds.map(() => true);
            this.updateView();
        }
    }

    updateProcess() {
    }

    distributeProcess() {
        let nums: number[] = [];
        let idList: number[] = [];
        this
        for (let i = 0; i < this.checkeds.length; i++) {
            if (this.checkeds[i] && this.processes[i].isDistributed == '0') {
                nums.push(+this.processes[i].id);
                idList.push(i);
                // this.processes[i].isDistributed = '1';
            }
        }

        if (nums.length > 0) {
            this.processService.TSDB_PROCESS_Distribute(nums).pipe(timeout(5000)).subscribe(response => {
                if (response['result'] != '0') {
                    this.showErrorMessage(response['errorDesc']);
                    this.updateView();
                    return;
                }
                else {
                    for (let i = 0; i < idList.length; i++) {
                        this.processes[idList[i]].isDistributed = '1';
                        this.statusBoxList[idList[i]] = 4;
                    }
                    this.showSuccessMessage("Điều phối thành công");
                    this.updateView();
                    // this.reloadPage();
                }
            },
                error => {
                    this.showErrorMessage(error.message);
                });
        }
        this.updateView();
        // this.reloadPage();
    }

    cancelDistributeProcess() {
        let nums: number[] = [];
        for (let i = 0; i < this.checkeds.length; i++) {
            if (this.checkeds[i] && this.processes[i].isDistributed == '1') {
                nums.push(+this.processes[i].id);
                this.processes[i].isDistributed = '0';
            }
        }

        if (nums.length > 0) {
            this.processService.TSDB_PROCESS_CancelDistribute(nums).pipe(timeout(5000)).subscribe(response => {
                if (response['result'] != '0') {
                    this.showErrorMessage(response['errorDesc']);
                    this.updateView();
                    return;
                }
                else this.showSuccessMessage("Hủy điều phối thành công");
            },
                error => {
                    this.showErrorMessage(error.message);
                });
        }
        this.updateView();
    }

    trackByProcess(index, process: TSDB_PROCESS_ENTITY): string {
        return index;
    }

    onReceivingTimeChange(event) {
        if (event) {
            this.inputModel.receivingTime = event.target.value;
            this.receivingTimeString = event.target.value;
            this.updateView();
        }
    }

    onChangeLocation(event, index) {
        if (event) {
            this.processes[index].locationId = event.id;
            this.processes[index].address = event.address;
            this.checkUpdate[index] = true;
            this.checkDisableTime(index);
            this.updateView();
        }
    }

    onChangeReqType(event, index) {
        if (event) {
            this.processes[index].reqTypeId = event.id;
            this.checkUpdate[index] = true;
            this.checkDisableTime(index);
            this.updateView();
        }
    }

    onSelectUnit(unit: TSDB_UNIT_ENTITY[], index) {
        if (unit) {
            this.processes[index].execUnitId = unit[0].id + '';
            this.processes[index].execUnitName = unit[0].unitName;
            this.execEmployeeItems = this.employeeItems.filter(x => x.unitId == unit[0].id);
            this.execEmployeeArray[index] = this.execEmployeeItems;
            this.checkUpdate[index] = true;

            this.checkDisableTime(index);
            this.updateView();
        }
    }

    onChangeEmployee(event, index) {
        if (event) {
            this.processes[index].execEmployeeId = event.id;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }

    onExecTimeChange(event, index) {
        if (event) {
            let checkDate = new Date(event.target.value);
            if (checkDate < new Date(this.currentTime)) {
                this.isShowErrorTime = true;
                this.updateView();
                return;
            }
            else {
                let totalReqCommit = this.checkRequiredCommit(index, this.checkLocation(index));
                if (totalReqCommit != -1) {
                    this.processes[index].execTime = event.target.value;
                    this.checkUpdate[index] = true;

                    let execTime = new Date(event.target.value);
                    execTime.setHours(execTime.getHours() + totalReqCommit);
                    let time = moment(execTime, 'YYYY-MM-DDTHH:mm');
                    this.processes[index].requiredCompletionTime = time;
                    this.disableRequiredTime[index] = true;
                    this.execTime[index] = event.target.value;
                    this.requiredTime[index] = time.toISOString().slice(0, 16);
                } else {
                    this.processes[index].execTime = event.target.value;
                    this.checkUpdate[index] = true;
                    this.disableRequiredTime[index] = false;
                    this.execTime[index] = event.target.value;
                }
            }
            this.updateView();
        }
    }

    onRequiredCompletionTimeChange(event, index) {
        if (event) {
            let checkDate = new Date(event.target.value);
            let execTime = new Date(this.processes[index].execTime.toISOString().slice(0, 16));
            execTime.setMinutes(execTime.getMinutes() + 15);
            if (checkDate < execTime) {
                this.isShowErrorTime = true;
                this.updateView();
                return;
            }
            else {
                this.processes[index].requiredCompletionTime = event.target.value;
                this.checkUpdate[index] = true;
                this.requiredTime[index] = event.target.value;
            }
            this.updateView();
        }
    }

    checkDisableTime(index) {
        if (this.processes[index].reqTypeId && this.processes[index].execUnitId && this.processes[index].locationId) {
            this.disableTime[index] = true;
        }
        else this.disableTime[index] = false;
    }

    checkLocation(index) {
        let number = this.processes[index].address.indexOf(",");
        let address = this.processes[index].address.slice(0, number);
        for (let i = 0; i < this.unitItems.length; i++) {
            if (this.processes[index].execUnitId == this.unitItems[i].id) {
                return this.unitItems[i].address.indexOf(address) != -1;
            }
        }
        return false;
    }

    checkRequiredCommit(index, check) {
        for (let i = 0; i < this.requestTypes.length; i++) {
            if (this.processes[index].reqTypeId == this.requestTypes[i].id) {
                if (check) {
                    if (this.requestTypes[i].requiredCommitInProvince) {
                        return this.requestTypes[i].totalTimeInProvince;
                    }
                    else return -1;
                }
                else {
                    if (this.requestTypes[i].requiredCommitOutProvince) {
                        return this.requestTypes[i].totalTimeOutProvince;
                    }
                    else return -1;
                }
            }
        }
    }

    onSelectAction(actionModal: TSDB_ACTION_MODAL_ENTITY) {
        if (actionModal) {
            for (let i = 0; i < this.checkeds.length; i++) {
                if (this.checkeds[i] && this.processes[i].state != "Đã từ chối") {
                    this.processes[i].actionId = actionModal.actionId;
                    this.processes[i].actionName = actionModal.actionName;
                    this.processes[i].reasonId = actionModal.reasonId;
                    this.processes[i].reasonName = actionModal.reasonName;
                    this.processes[i].reasonContent = actionModal.reasonContent;
                    this.checkUpdate[i] = true;
                }
            }
            this.updateView();
        }
    }

    async onSelectActionRow(actionModal: TSDB_ACTION_MODAL_ENTITY, index: number) {
        if (!actionModal) return;

        if (!actionModal.actionId || actionModal.actionId === "") {
            return this.showErrorMessage("Vui lòng chọn hành động");
        }

        if (this.processes[index].state !== "Đã từ chối") {
            this.processes[index].actionId = actionModal.actionId;
            this.processes[index].actionName = actionModal.actionName;
            this.processes[index].reasonId = actionModal.reasonId;
            this.processes[index].reasonName = actionModal.reasonName;
            this.processes[index].reasonContent = actionModal.reasonContent;
            this.checkUpdate[index] = true;
            this.actionList[index] = actionModal.actionName;

            try {
                let response = await this.processService.TSDB_PROCESS_Handle(
                    index + 1,
                    +this.processes[index].actionId,
                    +this.processes[index].reasonId,
                    this.processes[index].reasonContent
                ).pipe(timeout(5000)).toPromise();

                if (response['result'] !== '0') {
                    if (response['errorDesc']) {
                        this.showErrorMessage(response['errorDesc']);
                    } else {
                        this.showErrorMessage("Có lỗi xảy ra");
                    }
                    this.updateView();
                    return;
                } else {
                    this.showSuccessMessage("Thực hiện hành động thành công");
                }
            } catch (error) {
                this.showErrorMessage(error.message);
            }
        }
        this.updateView();
    }


    async search() {
        if (this.checkViewHistory && this.idx > 1) {
            this.showTableLoading();
            this.filterInputSearch = this.filterSearch;
            this.setSortingForFilterModel(this.filterInputSearch);

            if (this.inputModel.id) {
                this.filterInputSearch.reqId = this.inputModel.id;
            }

            try {
                let response = await this.requestService.TSDB_REQUEST_SearchHistory(this.filterInputSearch).pipe(timeout(5000)).toPromise();
                this.dataTable.records = response.items;
                this.dataTable.totalRecordsCount = response.totalCount;
                this.filterInputSearch.totalCount = response.totalCount;
                this.dataHistory = response.items;

                this.dataTable.records.forEach(() => this.currentIndexArray.push(0));
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }

            this.hideTableLoading();
        }
        else {
            this.filterInputSearch = this.filterSearch;
            this.setSortingForFilterModel(this.filterInputSearch);
            if (this.inputModel.id) {
                this.filterInputSearch.reqId = this.inputModel.id;
            }

            try {
                let response = await this.requestService.TSDB_REQUEST_SearchHistory(this.filterInputSearch).pipe(timeout(5000)).toPromise();
                this.dataTable.records = response.items;
                this.dataTable.totalRecordsCount = response.totalCount;
                this.filterInputSearch.totalCount = response.totalCount;
                this.dataHistory = response.items;

                this.dataTable.records.forEach(() => this.currentIndexArray.push(0));
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }
        }

        this.updateView();
    }

    selectReqType(reqType: string) {
        if (reqType == "Tất cả") {
            this.filterSearch.reqTypeName = "";
        }
        else this.filterSearch.reqTypeName = reqType;
        this.search();
        this.updateView();
    }

    file: File;
    async onSelectFile(file: File) {
        if (file) {
            // this.inputModel.attachedFileId = file.name;
            this.file = file;
            await this.fileUpload();
            this.updateView();
        }
    }

    async uploadFile(evt) {
        if (!evt.target.value) {
            return;
        }
        const allowedExtensions = ['.zip', '.raz', '.doc', '.docx', '.xls', '.xlsx', '.pdf', '.ppt', '.pptx', '.jpg', '.jpeg', '.png', '.gif'];
        let fileExtension = evt.target.files[0].name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes('.' + fileExtension)) {
            this.inputModel.attachedFileId = '';
            this.showErrorMessage("File không đúng định dạng");
            this.updateView();
            return;
        }
        this.file = evt.target.files[0];
        this.inputModel.attachedFileId = this.file.name;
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

    publicIds: string[] = [];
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
                        this.inputModel.attachedFileId = this.publicIds[0];
                    this.showSuccessMessage(this.l('ImportFileSuccess'));
                    // sub.unsubscribe();
                }
            })

        } catch (err) {
        }
    }

    async downloadFile() {
        if (this.publicIds && this.publicIds.length > 0) {
            this.httpClient = this.injector.get(HttpClient);
            
            const responseGet: any = await this.httpClient.get(`${this.linkDownload}?publicIds=${this.publicIds[0]}`).toPromise();

            if (responseGet && responseGet.result) {
                window.open(responseGet.result, '_blank');
            } else {
                this.showErrorMessage(this.l('ImportFileError'));
            }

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
    }

    async onChangeCluster(event) {
        if (event) {
            this.inputModel.execUnitId = event.id;

            let filterUnit = new TSDB_UNIT_ENTITY();
            filterUnit.maxResultCount = 10000;
            filterUnit.skipCount = 0;
            filterUnit.authStatus = "A";
            filterUnit.recordStatus = "1";
            filterUnit.clusterId = event.id;

            let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
            filterEmployee.maxResultCount = 10000;
            filterEmployee.skipCount = 0;
            filterEmployee.authStatus = "A";
            filterEmployee.recordStatus = "1";
            filterEmployee.clusterId = event.id;

            try {
                let unitObservable = this.tSDBUnitService.TSDB_UNIT_Search(filterUnit);
                let employeeObservable = this.tSDBEmployeeService.TSDB_EMPLOYEE_Search(filterEmployee);

                let [unitResponse, employeeResponse] = await forkJoin([unitObservable, employeeObservable]).pipe(timeout(5000)).toPromise();

                if (unitResponse.items) {
                    this.unitItems = unitResponse.items;
                } else this.unitItems = [];

                if (employeeResponse.items) {
                    this.employeeItems = employeeResponse.items;
                } else this.employeeItems = [];

            }
            catch (error) {
                this.showErrorMessage(error.message);
            }

            this.updateView();
        }
    }

    getStatusInfo(status: number) {
        let color = '';
        let title = '';

        switch (status) {
            case 0:
                color = '#00ffff';
                title = 'Quy trình chưa được điều phối';
                break;
            case 1:
                color = '#F1C232';
                title = 'Quy trình đã hoàn thành nhưng hết hạn';
                break;
            case 2:
                color = '#4CFF4C';
                title = 'Quy trình đã hoàn thành';
                break;
            case 3:
                color = '#FF4C4C';
                title = 'Quy trình đã hết hạn';
                break;
            case 4:
                color = '#5A5AFF';
                title = 'Quy trình đã điều phối';
                break;
            default:
                break;
        }

        return { color, title };
    }

    getReqTypeName(reqTypeId: number): string {
        const reqType = this.requestTypes.find(type => +type.id === +reqTypeId);
        return reqType ? reqType.reqTypeName : '';
    }

    getEmployeeName(execEmployeeId: number, employeeArray: any[]): string {
        const employee = employeeArray.find(emp => emp.id === execEmployeeId);
        return employee ? employee.employeeName : '';
    }

    getLocationName(locationId: number): string {
        const location = this.locationItems.find(loc => +loc.id === +locationId);
        return location ? location.locationName : '';
    }

    prev(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] > 0) ? this.currentIndexArray[index] - 1 : this.dataTable.records[index].images.length - 1;
    }

    next(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] < this.dataTable.records[index].images.length - 1) ? this.currentIndexArray[index] + 1 : 0;
    }

    openImageModal(image: string) {
        window.open(image, '_blank');
    }

    onSelectExecuteUnit(unit: TSDB_UNIT_ENTITY[]) {
        if (unit) {
            this.inputModel.reqUnitId = unit[0].id + '';
            this.inputModel.reqUnitName = unit[0].unitName;
            this.updateView();
        }
    }

    onSelectEmployee(employee: TSDB_EMPLOYEE_ENTITY[]) {
        if (employee) {
            this.inputModel.recordManagerId = employee[0].id + '';
            this.inputModel.recordManagerName = employee[0].employeeName
            this.updateView();
        }
    }
}
