import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit, ViewChild } from "@angular/core";
import { TSDB_ReasonServiceProxy, TSDB_REASON_ENTITY, AsposeServiceProxy, ReportInfo, TSDB_ACTION_ENTITY, TSDB_ActionServiceProxy} from "@shared/service-proxies/service-proxies";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";

@Component({
    templateUrl: './reason-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class ReasonListComponent extends ListComponentBase<TSDB_REASON_ENTITY> implements IUiAction<TSDB_REASON_ENTITY>, OnInit, AfterViewInit {
    filterInput: TSDB_REASON_ENTITY = new TSDB_REASON_ENTITY();

    constructor(injector: Injector,
        private asposeService : AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private actionService: TSDB_ActionServiceProxy,
        private _reasonService: TSDB_ReasonServiceProxy) {
        super(injector);
        this.initFilter();
    }

    @ViewChild('actionName') actionName: Select2CustomComponent;

    actionItems: TSDB_ACTION_ENTITY[];

    initDefaultFilter() {
    }

    initCombobox() {
        let filterAction = new TSDB_ACTION_ENTITY();
        filterAction.maxResultCount = 10000;
        filterAction.skipCount = 0;
        filterAction.authStatus = "A";
        filterAction.recordStatus = "1";

        this.actionService.TSDB_ACTION_Search(filterAction).pipe(timeout(5000)).subscribe(response => {
            if (response.items) {
                this.actionItems = response.items;
            }
            else this.actionItems = [];
        },
        error => {
            this.showErrorMessage(error.message);
        });

        this.updateView();
    }

    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('Reason', true, true, false, true, true, true, false, true);
        this.appToolbar.setEnableForListPage();
        this.initCombobox();

        setTimeout(()=>{this.filterInputSearch=this.filterInput,this.search()}, 1000);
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

        reportInfo.pathName = "/COMMON/BC_LYDO.xlsx";
        reportInfo.storeName = "rpt_BC_LYDO";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    search(): void {
        this.showTableLoading();
        console.log("test reason");
        this.setSortingForFilterModel(this.filterInputSearch);

        this._reasonService.TSDB_REASON_Search(this.filterInputSearch)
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

        // this.updateView();
    }


    onAdd(): void {
        this.navigatePassParam('/app/admin/reason-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_REASON_ENTITY): void {
        this.navigatePassParam('/app/admin/reason-edit', { id: item.id }, { item: JSON.stringify(item) });

    }

    onDelete(item: TSDB_REASON_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.reasonName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve){
                        item.recordStatus = '0';
                        this._reasonService.TSDB_REASON_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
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
                        this._reasonService.TSDB_REASON_Del(item.id)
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

    onApprove(item: TSDB_REASON_ENTITY): void {

    }

    onViewDetail(item: TSDB_REASON_ENTITY): void {
        this.navigatePassParam('/app/admin/reason-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onResetSearch(): void {
        this.filterInput = new TSDB_REASON_ENTITY();
        this.changePage(0);
    }
}
