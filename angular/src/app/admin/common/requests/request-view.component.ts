import { Component, Injector, ViewChild, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, Type, Inject, Optional } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_RequestServiceProxy, TSDB_REQUEST_ENTITY, UltilityServiceProxy, TSDB_ProcessServiceProxy, TSDB_PROCESS_ENTITY, TSDB_RequestTypeServiceProxy, TSDB_REQTYPE_ENTITY, TSDB_LocationServiceProxy, TSDB_LOCATION_ENTITY, AsposeServiceProxy, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY, TSDB_REQUEST_HISTORY_ENTITY, TSDB_ACTION_ENTITY, TSDB_ACTION_MODAL_ENTITY, API_BASE_URL, TSDB_CLUSTER_ENTITY, TSDB_ClusterServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, filter, timeout } from 'rxjs/operators';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import * as moment from 'moment';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';
import { HttpClient, HttpRequest, HttpHeaders, HttpEventType, HttpResponse } from "@angular/common/http";
import { FileDownloadService } from "@shared/utils/file-download.service";

@Component({
    templateUrl: './request-view.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
    styleUrls: ['request-view.component.css']
})
export class RequestViewComponent extends ListComponentBase<TSDB_REQUEST_HISTORY_ENTITY> implements OnInit, IUiAction<TSDB_REQUEST_HISTORY_ENTITY>, AfterViewInit {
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
    isApproveFunct: boolean;
    currentTime = new Date().toISOString().slice(0, 16);
    linkDownload: string = '/api/File/GetFiles';

    get disableInput(): boolean {
        return this.editPageState == EditPageState.viewDetail;
    }

    requestTypes: TSDB_REQTYPE_ENTITY[];
    locationItems: TSDB_LOCATION_ENTITY[];
    unitItems: TSDB_UNIT_ENTITY[];
    clusterItems: TSDB_CLUSTER_ENTITY[];
    employeeItems: TSDB_EMPLOYEE_ENTITY[];
    receivingTimeString: any;
    dataHistory: TSDB_REQUEST_HISTORY_ENTITY[] = [];

    processes: TSDB_PROCESS_ENTITY[] = [];

    execAreaItems: any[] = [{ id: 'Trong tỉnh', areaName: "Trong tỉnh" }, { id: 'Ngoài tỉnh', areaName: "Ngoài tỉnh" }];

    checkViewHistory: boolean = false;
    callFilter: boolean = true;
    reqTypeNameList: string[] = [];
    idx: number = 0;
    currentIndexArray: number[] = [];

    ngOnInit(): void {
        this.appToolbar.setRole('Request', false, false, false, false, false, false, true, false);
        this.appToolbar.setEnableForViewDetailPage();
        this.getRequest();
        this.appToolbar.setUiAction(this);

        // this.viewHistory();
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

        let filterDivision = new TSDB_LOCATION_ENTITY();
        filterDivision.maxResultCount = 10000;
        filterDivision.skipCount = 0;
        filterDivision.authStatus = "A";
        filterDivision.recordStatus = "1";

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
            let locationObservable = this.locationService.TSDB_LOCATION_Search(filterDivision);
            let unitObservable = this.tSDBUnitService.TSDB_UNIT_Search(filterUnit);
            let employeeObservable = this.tSDBEmployeeService.TSDB_EMPLOYEE_Search(filterEmployee);
            let clusterObservable = this.clusterService.TSDB_CLUSTER_Search(filterCluster);
            let processObservable = this.processService.TSDB_PROCESS_Search(filterProcess);

            let [reqTypeResponse, locationResponse, unitResponse, employeeResponse, clusterResponse, processResponse] = await forkJoin([reqTypeObservable, locationObservable, unitObservable, employeeObservable, clusterObservable, processObservable]).pipe(timeout(5000)).toPromise();

            if (reqTypeResponse.items) {
                this.requestTypes = reqTypeResponse.items;
                console.log("this.requestTypes", this.requestTypes);
            } else this.requestTypes = [];

            if (locationResponse.items) {
                this.locationItems = locationResponse.items;
                console.log("this.locationItems", this.locationItems);
            } else this.locationItems = [];

            if (unitResponse.items) {
                this.unitItems = unitResponse.items;
                console.log("this.unitItems", this.unitItems);
            } else this.unitItems = [];

            if (employeeResponse.items) {
                this.employeeItems = employeeResponse.items;
                console.log("this.employeeItems", this.employeeItems);
            } else this.employeeItems = [];

            if (clusterResponse.items) {
                this.clusterItems = clusterResponse.items;
                console.log("this.clusterItems", this.clusterItems);
            } else this.clusterItems = [];

            if (processResponse.items) {
                this.processes = processResponse.items;
                this.inputModel.processes = processResponse.items;
                console.log("this.process", this.processes);
                for (let i = 0; i < this.processes.length; i++) {
                    this.reqTypeNameList.push(this.processes[i].reqTypeName);
                }
                if (this.reqTypeNameList) this.reqTypeNameList.push("Tất cả");
            } else this.processes = [];
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }

    getRequest() {
        // this.route.queryParams.subscribe(params => {
        //     console.log("params", params);
        //     if (params['item']) {
        //         this.inputModel = JSON.parse(params['item']);
        //         if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
        //             this.appToolbar.setButtonApproveEnable(false);
        //         }
        //         this.receivingTimeString = this.inputModel.receivingTime.toISOString().slice(0, 16);
        //         if (this.inputModel.attachedFileId) {
        //             this.publicIds.push(this.inputModel.attachedFileId);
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
            }
        },
            error => {
                this.showErrorMessage(error.message);
            });

        this.updateView();
    }

    saveInput() {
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
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.reqCode)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.requestService.TSDB_REQUEST_App(this.inputModel.id)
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

    trackByProcess(index, process: TSDB_PROCESS_ENTITY): string {
        return index;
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

    async initialSearch() {
        if (this.checkViewHistory && this.idx > 1) {
            this.showTableLoading();
            this.filterInputSearch = this.filterSearch;
            this.setSortingForFilterModel(this.filterInputSearch);
            if (this.inputModel.id) {
                this.filterInputSearch.reqId = this.inputModel.id;
            }

            try {
                let response = await this.requestService.TSDB_REQUEST_SearchHistory(this.filterInputSearch).pipe(timeout(5000)).toPromise();
                this.dataHistory = response.items;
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
                this.dataHistory = response.items;
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }
        }

        this.updateView();
    }

    onReceivingTimeChange(event) {
        if (event) {
            this.inputModel.receivingTime = event.target.value;
            this.receivingTimeString = event.target.value;
            this.updateView();
        }
    }

    selectReqType(reqType: string) {
        if (reqType === "Tất cả") {
            this.filterSearch.reqTypeName = "";
        }
        else this.filterSearch.reqTypeName = reqType;
        this.search();
        this.updateView();
    }

    file: File;

    async uploadFile(evt) {
        if (!evt.target.value) {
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

    prev(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] > 0) ? this.currentIndexArray[index] - 1 : this.dataTable.records[index].images.length - 1;
    }

    next(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] < this.dataTable.records[index].images.length - 1) ? this.currentIndexArray[index] + 1 : 0;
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

    openImageModal(image: string) {
        window.open(image, '_blank');
    }
}
