import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit, ViewChild } from "@angular/core";
import { TSDB_TimeOffServiceProxy, TSDB_TIME_OFF_ENTITY, AsposeServiceProxy, ReportInfo, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY } from "@shared/service-proxies/service-proxies";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";
import { id } from "@node_modules/@swimlane/ngx-charts/release/utils";
import * as moment from 'moment';

@Component({
    templateUrl: './time-off-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
    styleUrls: ['time-off-list.component.css']
})

export class TimeOffListComponent extends ListComponentBase<TSDB_TIME_OFF_ENTITY> implements IUiAction<TSDB_TIME_OFF_ENTITY>, OnInit, AfterViewInit {
    filterInput: TSDB_TIME_OFF_ENTITY = new TSDB_TIME_OFF_ENTITY();

    constructor(injector: Injector,
        private asposeService : AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private employeeService: TSDB_EmployeeServiceProxy,
        private _timeEmployeeService: TSDB_TimeOffServiceProxy) {
        super(injector);
        this.initFilter();
    }

    @ViewChild('employeeName') employeeName: Select2CustomComponent;

    employeeItems: TSDB_EMPLOYEE_ENTITY[];

    currentIndexArray: number[] = [];

    initDefaultFilter() {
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
        // this.employeeService.TSDB_EMPLOYEE_Search(filterEmployee).pipe(timeout(5000)).subscribe(response => {
        //     if (response.items) {
        //         this.employeeItems = response.items;
        //     }
        //     else this.employeeItems = [];

        //     console.log("this.employeeItems 2: ", this.employeeItems);
        // },
        // error => {
        //     this.showErrorMessage(error.message);
        // });

        console.log("this.employeeItems 2: ", this.employeeItems);
        this.updateView();
    }

    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('TimeOff', true, true, false, true, true, true, false, true);
        this.appToolbar.setEnableForListPage();
        this.initCombobox();

        // setTimeout(()=>{this.filterInputSearch=this.filterInput,this.search()}, 1000);
        setTimeout(()=>{this.filterInputSearch=this.filterInput,this.fakeData()}, 1000);

    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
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

        reportInfo.pathName = "/COMMON/BC_THOI_GIAN_NGHI.xlsx";
        reportInfo.storeName = "rpt_BC_THOI_GIAN_NGHI";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    data: TSDB_TIME_OFF_ENTITY = new TSDB_TIME_OFF_ENTITY();
    

    fakeData(): void {
        console.log("fake data");
        this.data.id = "1";
        this.data.timeOffCode = "T-001";
        this.data.employeeName = "Nguyễn Văn A";
        this.data.employeeCode = "NV001";
        this.data.employeeId = 1;
        this.data.startTime = moment("2025-05-01T08:00:00");
        this.data.endTime = moment("2025-05-02T17:00:00");
        this.data.reason = "Nghỉ phép";
        this.data.recordStatus = "1";
        this.data.authStatus = AuthStatusConsts.Approve;
        this.data.proofs = "https://res.cloudinary.com/collateral/image/upload/f_auto,q_auto/fn73flvnwiyenbn8fhcs"
        this.filterInputSearch.totalCount = 1;
        this.filterInputSearch.skipCount = 0;
        this.filterInputSearch.maxResultCount = 100;
        this.dataTable.records = [this.data];
        this.dataTable.totalRecordsCount = 1;
        this.dataTable.records.forEach(() => this.currentIndexArray.push(0));
        this.appToolbar.setEnableForListPage();
        this.updateView();
    }

    search(): void {
        this.showTableLoading();
        console.log("test time employee");
        this.setSortingForFilterModel(this.filterInputSearch);

        this._timeEmployeeService.TSDB_TIME_OFF_Search(this.filterInputSearch)
            .pipe(timeout(5000), finalize(() => this.hideTableLoading()))
            .subscribe(result => {
                this.dataTable.records = result.items;
                this.dataTable.totalRecordsCount = result.totalCount;
                this.filterInputSearch.totalCount = result.totalCount;

                this.dataTable.records.forEach(() => this.currentIndexArray.push(0));
                this.appToolbar.setEnableForListPage();
                this.updateView();
            },
            error => {
                this.showErrorMessage(error.message);
            });

        // this.updateView();
    }


    onAdd(): void {
        this.navigatePassParam('/app/admin/time-off-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_TIME_OFF_ENTITY): void {
        this.navigatePassParam('/app/admin/time-off-edit', { id: item.id }, { item: JSON.stringify(item) });

    }

    onDelete(item: TSDB_TIME_OFF_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.timeOffCode),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve){
                        item.recordStatus = '0';
                        this._timeEmployeeService.TSDB_TIME_OFF_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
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
                        this._timeEmployeeService.TSDB_TIME_OFF_Del(item.id)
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

    onApprove(item: TSDB_TIME_OFF_ENTITY): void {

    }

    onViewDetail(item: TSDB_TIME_OFF_ENTITY): void {
        this.navigatePassParam('/app/admin/time-off-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onResetSearch(): void {
        this.filterInput = new TSDB_TIME_OFF_ENTITY();
        this.changePage(0);
    }

    openImageModal(image: string) {
    
    }

    prev(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] > 0) ? this.currentIndexArray[index] - 1 : this.dataTable.records[index].proofs.length - 1;
    }

    next(index: number): void {
        this.currentIndexArray[index] = (this.currentIndexArray[index] < this.dataTable.records[index].proofs.length - 1) ? this.currentIndexArray[index] + 1 : 0;
    }
}
