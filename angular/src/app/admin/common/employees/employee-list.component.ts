import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewChild, ViewEncapsulation, ElementRef, AfterViewInit } from "@angular/core";
import { TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, CM_BRANCH_ENTITY, DepartmentServiceProxy, CM_DEPARTMENT_ENTITY, BranchServiceProxy, ReportInfo, AsposeServiceProxy, } from "@shared/service-proxies/service-proxies";
import { LazyLoadEvent } from "primeng/api";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";

import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";

@Component({
    templateUrl: './employee-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class EmployeeListComponent extends ListComponentBase<TSDB_EMPLOYEE_ENTITY> implements IUiAction<TSDB_EMPLOYEE_ENTITY>, OnInit, AfterViewInit {
    filterInput: TSDB_EMPLOYEE_ENTITY = new TSDB_EMPLOYEE_ENTITY();
    departments: CM_DEPARTMENT_ENTITY[];
    branchs: CM_BRANCH_ENTITY[];

    constructor(injector: Injector,
        private fileDownloadService: FileDownloadService,
        private asposeService: AsposeServiceProxy,
        private _departmentService: DepartmentServiceProxy,
        private _branchService: BranchServiceProxy,
        private _employeeService: TSDB_EmployeeServiceProxy) {
        super(injector);

        this.initFilter();
    }

    initDefaultFilter() {

    }


    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('Employee', true, true, false, true, true, true, false, true);
        this.appToolbar.setEnableForListPage();
        this.initCombobox();
        
        setTimeout(()=>{this.filterInputSearch=this.filterInput,this.search()}, 1000);
    }

    initCombobox() {
        let filterCombobox = this.getFillterForCombobox();

        this._branchService.cM_BRANCH_Search(filterCombobox).pipe(timeout(5000)).subscribe(response => {
            this.branchs = response.items;
            this.updateView();
        },
        error => {
            this.showErrorMessage(error.message);
        });

        this.onChangeBranch(undefined);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
    }

    exportToExcel() {
        let reportInfo = new ReportInfo();
        reportInfo.typeExport = ReportTypeConsts.Excel;
        this.initFilterInputSearch();

        let reportFilter = { ...this.filterInputSearch };

        reportFilter.maxResultCount = -1;

        reportInfo.parameters = this.GetParamsFromFilter(reportFilter)

        reportInfo.values = this.GetParamsFromFilter({
            A1: this.l('CompanyReportHeader')
        });

        reportInfo.pathName = "/COMMON/BC_NHANVIEN.xlsx";
        reportInfo.storeName = "CM_EMPLOYEE_Search";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    initFilterInputSearch() {
    }

    search(): void {
        this.showTableLoading();

        this.initFilterInputSearch();

        this.setSortingForFilterModel(this.filterInputSearch);

        this._employeeService.TSDB_EMPLOYEE_Search(this.filterInputSearch)
            .pipe(timeout(5000), finalize(() => this.hideTableLoading()))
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
        this.navigatePassParam('/app/admin/employee-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_EMPLOYEE_ENTITY): void {
        this.navigatePassParam('/app/admin/employee-edit', { id: item.id }, { item: JSON.stringify(item) });
    }

    onDelete(item: TSDB_EMPLOYEE_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.employeeName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve){
                        item.recordStatus = '0';
                        this._employeeService.TSDB_EMPLOYEE_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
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
                        this._employeeService.TSDB_EMPLOYEE_Del(item.id)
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

    onApprove(item: TSDB_EMPLOYEE_ENTITY): void {

    }

    onViewDetail(item: TSDB_EMPLOYEE_ENTITY): void {
        this.navigatePassParam('/app/admin/employee-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onChangeBranch(branch: CM_BRANCH_ENTITY) {
        if (!branch) {
            branch = { brancH_ID: this.appSession.user.subbrId } as any
        }
        this.filterInput.depId = undefined;
        let filterCombobox = this.getFillterForCombobox();
        filterCombobox.brancH_ID = branch.brancH_ID;
        this._departmentService.cM_DEPARTMENT_Search(filterCombobox).pipe(timeout(5000)).subscribe(response => {
            this.departments = response.items;
            this.updateView();
        },
        error => {
            this.showErrorMessage(error.message);
        });
    }

    onResetSearch(): void {
        this.filterInput = new TSDB_EMPLOYEE_ENTITY();
        this.changePage(0);
    }
}
