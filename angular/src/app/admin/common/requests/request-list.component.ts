import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit, ViewChild, ElementRef } from "@angular/core";
import { TSDB_RequestServiceProxy, TSDB_REQUEST_ENTITY, DeptGroupServiceProxy,BranchServiceProxy,CM_BRANCH_ENTITY, CM_DEPT_GROUP_ENTITY, ReportInfo, AsposeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_EmployeeServiceProxy, TSDB_UNIT_ENTITY, TSDB_UnitServiceProxy, TSDB_STATUS_ENTITY, TSDB_StatusServiceProxy, TSDB_PROCESS_STEP_ENTITY, TSDB_ProcessStepServiceProxy, TSDB_REQTYPE_ENTITY, TSDB_RequestTypeServiceProxy} from "@shared/service-proxies/service-proxies";
import { LazyLoadEvent } from "primeng/api";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { filter } from "lodash";
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";
import { forkJoin } from 'rxjs';

@Component({
    templateUrl: './request-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class RequestListComponent extends ListComponentBase<TSDB_REQUEST_ENTITY> implements IUiAction<TSDB_REQUEST_ENTITY>, OnInit, AfterViewInit {

    filterInput: TSDB_REQUEST_ENTITY = new TSDB_REQUEST_ENTITY();
    deptGroups: CM_DEPT_GROUP_ENTITY[];
    branchs: CM_BRANCH_ENTITY[];

    @ViewChild('startReceiptDateInput') startReceiptDateInput: ElementRef;
    @ViewChild('endReceiptDateInput') endReceiptDateInput: ElementRef;
    @ViewChild('startExecDateInput') startExecDateInput: ElementRef;
    @ViewChild('endExecDateInput') endExecDateInput: ElementRef;
    @ViewChild('startEndDateInput') startEndDateInput: ElementRef;
    @ViewChild('endEndDateInput') endEndDateInput: ElementRef;

    constructor(injector: Injector,
        private fileDownloadService: FileDownloadService,
        private asposeService: AsposeServiceProxy,
        private _deptGroupService: DeptGroupServiceProxy,
        private _requestService: TSDB_RequestServiceProxy,
        private branchService: BranchServiceProxy,
        private _employeeService: TSDB_EmployeeServiceProxy,
        private _unitService: TSDB_UnitServiceProxy,
        private _statusService: TSDB_StatusServiceProxy,
        private _processStepService: TSDB_ProcessStepServiceProxy,
        private _requestTypeService: TSDB_RequestTypeServiceProxy
    ) {
        super(injector);
        this.initFilter();
    }

    unitItems: TSDB_UNIT_ENTITY[];
    statusItems: TSDB_STATUS_ENTITY[];
    processStepItems: TSDB_PROCESS_STEP_ENTITY[];
    requestTypeItems: TSDB_REQTYPE_ENTITY[];
    employeeItems: TSDB_EMPLOYEE_ENTITY[];
    maxResultCountItems: any[] = [{id: 300, name: '300'}, {id: 500, name: '500'}, {id: 600, name: '600'}, {id: 700, name: '700'}, {id: 800, name: '800'}, {id: 1000, name: '1000'}];

    // async initDefaultFilter() {
    //     this.filterInput.maxResultCount = 300;
    //     let filterUnit = new TSDB_UNIT_ENTITY();
    //     filterUnit.maxResultCount = 10000;
    //     filterUnit.skipCount = 0;
    //     filterUnit.authStatus = "A";
    //     filterUnit.recordStatus = "1";

    //     try {
    //         let response = await this._unitService.TSDB_UNIT_Search(filterUnit).toPromise();
    //         let items = response.items;
    //         this.unitItems = items;
    //         console.log("this.unitItems", this.unitItems);
    //     }
    //     catch (error) {
    //         console.log("error", error);
    //     }

    //     let filterReqType = new TSDB_REQTYPE_ENTITY();
    //     filterReqType.maxResultCount = 500;
    //     filterReqType.skipCount = 0;
    //     filterReqType.authStatus = "A";
    //     filterReqType.recordStatus = "1";

    //     try {
    //         let response = await this._requestTypeService.TSDB_REQTYPE_Search(filterReqType).toPromise();
    //         let items = response.items;
    //         this.requestTypeItems = items;
    //         console.log("this.requestTypeItems", this.requestTypeItems);
    //     }
    //     catch (error) {
    //         console.log("error", error);
    //     }

    //     let filterStatus = new TSDB_STATUS_ENTITY();
    //     filterStatus.maxResultCount = 500;
    //     filterStatus.skipCount = 0;
    //     filterStatus.authStatus = "A";
    //     filterStatus.recordStatus = "1";

    //     try {
    //         let response = await this._statusService.TSDB_STATUS_Search(filterStatus).toPromise();
    //         let items = response.items;
    //         this.statusItems = items;
    //         console.log("this.statusItems", this.statusItems);
    //     }
    //     catch (error) {
    //         console.log("error", error);
    //     }

    //     let filterProcessStep = new TSDB_PROCESS_STEP_ENTITY();
    //     filterProcessStep.maxResultCount = 500;
    //     filterProcessStep.skipCount = 0;
    //     filterProcessStep.authStatus = "A";
    //     filterProcessStep.recordStatus = "1";

    //     try {
    //         let response = await this._processStepService.TSDB_PROCESS_STEP_Search(filterProcessStep).toPromise();
    //         let items = response.items;
    //         this.processStepItems = items;
    //         console.log("this.processStepItems", this.processStepItems);
    //     }
    //     catch (error) {
    //         console.log("error", error);
    //     }

    //     let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
    //     filterEmployee.maxResultCount = 500;
    //     filterEmployee.skipCount = 0;
    //     filterEmployee.authStatus = "A";
    //     filterEmployee.recordStatus = "1";

    //     try {
    //         let response = await this._employeeService.TSDB_EMPLOYEE_Search(filterEmployee).toPromise();
    //         let items = response.items;
    //         this.employeeItems = items;
    //         console.log("this.employeeItems", this.employeeItems);
    //     }
    //     catch (error) {
    //         console.log("error", error);
    //     }

    //     this.updateView();
    // }

    async initDefaultFilter() {
        this.filterInput.maxResultCount = 300;
        let filterUnit = new TSDB_UNIT_ENTITY();
        filterUnit.maxResultCount = 10000;
        filterUnit.skipCount = 0;
        filterUnit.authStatus = "A";
        filterUnit.recordStatus = "1";

        let filterReqType = new TSDB_REQTYPE_ENTITY();
        filterReqType.maxResultCount = 500;
        filterReqType.skipCount = 0;
        filterReqType.authStatus = "A";
        filterReqType.recordStatus = "1";

        let filterStatus = new TSDB_STATUS_ENTITY();
        filterStatus.maxResultCount = 500;
        filterStatus.skipCount = 0;
        filterStatus.authStatus = "A";
        filterStatus.recordStatus = "1";
        
        let filterProcessStep = new TSDB_PROCESS_STEP_ENTITY();
        filterProcessStep.maxResultCount = 500;
        filterProcessStep.skipCount = 0;
        filterProcessStep.authStatus = "A";
        filterProcessStep.recordStatus = "1";
        
        let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
        filterEmployee.maxResultCount = 500;
        filterEmployee.skipCount = 0;
        filterEmployee.authStatus = "A";
        filterEmployee.recordStatus = "1";

        try {
            let unitObservable = this._unitService.TSDB_UNIT_Search(filterUnit);
            let reqTypeObservable = this._requestTypeService.TSDB_REQTYPE_Search(filterReqType);
            let statusObservable = this._statusService.TSDB_STATUS_Search(filterStatus);
            let processStepObservable = this._processStepService.TSDB_PROCESS_STEP_Search(filterProcessStep);
            let employeeObservable = this._employeeService.TSDB_EMPLOYEE_Search(filterEmployee);
            let [unitResponse, reqTypeResponse, statusResponse, processStepResponse, employeeResponse] = await forkJoin([unitObservable, reqTypeObservable, statusObservable, processStepObservable, employeeObservable]).pipe(timeout(5000)).toPromise();

            if (unitResponse.items) {
                this.unitItems = unitResponse.items;
                console.log("this.unitItems", this.unitItems);
            } else this.unitItems = [];

            if (reqTypeResponse.items) {
                this.requestTypeItems = reqTypeResponse.items;
                console.log("this.requestTypeItems", this.requestTypeItems);
            } else this.requestTypeItems = [];

            if (statusResponse.items) {
                this.statusItems = statusResponse.items;
                console.log("this.statusItems", this.statusItems);
            } else this.statusItems = [];

            if (processStepResponse.items) {
                this.processStepItems = processStepResponse.items;
                console.log("this.processStepItems", this.processStepItems);
            } else this.processStepItems = [];

            if (employeeResponse.items) {
                this.employeeItems = employeeResponse.items;
                console.log("this.employeeItems", this.employeeItems);
            } else this.employeeItems = [];
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }

    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('Request', true, true, false, true, true, true, false, true);
        this.appToolbar.setEnableForListPage();

        // set default date 
        const today = new Date();
        const firstDayOfMonth = new Date(today.getFullYear(), today.getMonth(), 1);
        const formattedStartDate = this.formatDate(firstDayOfMonth);
        const lastDayOfMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0);
        const formattedEndDate = this.formatDate(lastDayOfMonth);

        this.startReceiptDateInput.nativeElement.value = formattedStartDate;
        this.endReceiptDateInput.nativeElement.value = formattedEndDate;
        this.startEndDateInput.nativeElement.value = formattedStartDate;
        this.endEndDateInput.nativeElement.value = formattedEndDate;
        this.startExecDateInput.nativeElement.value = formattedStartDate;
        this.endExecDateInput.nativeElement.value = formattedEndDate;

        setTimeout(()=>{this.filterInputSearch=this.filterInput,this.search()}, 1000);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
    }

    formatDate(date: Date): string {
        const year = date.getFullYear();
        const month = (date.getMonth() + 1).toString().padStart(2, '0');
        const day = date.getDate().toString().padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    exportToExcel() {
        let reportInfo = new ReportInfo();
        reportInfo.typeExport = ReportTypeConsts.Excel;

        let reportFilter = { ...this.filterInputSearch };

        reportFilter.maxResultCount = -1;

        reportInfo.parameters = this.GetParamsFromFilter(reportFilter)

        reportInfo.values = this.GetParamsFromFilter({
            A1 : this.l('CompanyReportHeader')
        });

        reportInfo.pathName = "/COMMON/BC_PHONGBAN.xlsx";
        //reportInfo.storeName = "rpt_BC_PHONGBAN";
        reportInfo.storeName = "TSDB_REQUEST_Search";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    search(): void {
        this.showTableLoading();
        let maxCount = this.filterInputSearch.maxResultCount;
        this.setSortingForFilterModel(this.filterInputSearch);
        if (maxCount > this.filterInputSearch.maxResultCount) {
            this.filterInputSearch.maxResultCount = maxCount;
        }
        this._requestService.TSDB_REQUEST_Search(this.filterInputSearch)
            .pipe(timeout(30000), finalize(() => this.hideTableLoading()))
            .subscribe(result => {
                this.dataTable.records = result.items;
                this.dataTable.totalRecordsCount = result.totalCount;
                this.filterInputSearch.totalCount = result.totalCount;
                this.appToolbar.setEnableForListPage();
                this.updateView();
            },
            error => {
                this.showErrorMessage(error.message);
            });
    }

    onAdd(): void {
        this.navigatePassParam('/app/admin/request-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_REQUEST_ENTITY): void {
        console.log("item", item);
        this.navigatePassParam('/app/admin/request-edit', { id: item.id }, { item: JSON.stringify(item) });
    }

    onDelete(item: TSDB_REQUEST_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.reqCode),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve) {
                        item.recordStatus = '0';
                        this._requestService.TSDB_REQUEST_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
                            if (!response.id) {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.showSuccessMessage(this.l('SuccessfullyDeleted'));
                                this.filterInputSearch.totalCount = 0;
                                this.reloadPage();
                            }
                        },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                    }
                    else {
                        this._requestService.TSDB_REQUEST_Del(item.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (response.result != '0') {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.showSuccessMessage(this.l('SuccessfullyDeleted'));
                                this.filterInputSearch.totalCount = 0;
                                this.reloadPage();
                            }
                        },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                    }
                }
            }
        );
    }

    onApprove(item: TSDB_REQUEST_ENTITY): void {

    }

    onViewDetail(item: TSDB_REQUEST_ENTITY): void {
        console.log("item", item);
        this.navigatePassParam('/app/admin/request-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onResetSearch(): void {
        this.filterInput = new TSDB_REQUEST_ENTITY();
        this.changePage(0);
    }

    onSelectBranch(branch: CM_BRANCH_ENTITY) {
        this.appToolbar.search();
    }

    onSelectKhoi(khoi: CM_DEPT_GROUP_ENTITY) {
        this.appToolbar.search();
    }
}
