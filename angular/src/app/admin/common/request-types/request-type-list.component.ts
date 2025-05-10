import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit } from "@angular/core";
import { TSDB_RequestTypeServiceProxy, TSDB_REQTYPE_ENTITY, AsposeServiceProxy, ReportInfo, } from "@shared/service-proxies/service-proxies";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";

@Component({
    templateUrl: './request-type-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class RequestTypeListComponent extends ListComponentBase<TSDB_REQTYPE_ENTITY> implements IUiAction<TSDB_REQTYPE_ENTITY>, OnInit, AfterViewInit {
    filterInput: TSDB_REQTYPE_ENTITY = new TSDB_REQTYPE_ENTITY();

    constructor(injector: Injector,
        private asposeService : AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private _requestTypeService: TSDB_RequestTypeServiceProxy) {
        super(injector);
        this.initFilter();
    }

    resultTypeItems: any = [{ id: '', resultTypeName: this.l('SelectAll')}, { id: 'Thành công/ Không thành công', resultTypeName: "Thành công/ Không thành công"}, { id: 'Nhận kết quả/ Nhận phiếu hẹn', resultTypeName: "Nhận kết quả/ Nhận phiếu hẹn"}];

    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('RequestType', true, true, false, true, true, true, false, true);
        this.appToolbar.setEnableForListPage();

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

        reportInfo.pathName = "/COMMON/BC_LOAIYEUCAU.xlsx";
        reportInfo.storeName = "rpt_BC_LOAIYEUCAU";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    search(): void {
        this.showTableLoading();

        this.setSortingForFilterModel(this.filterInputSearch);

        this._requestTypeService.TSDB_REQTYPE_Search(this.filterInputSearch)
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
        this.navigatePassParam('/app/admin/request-type-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_REQTYPE_ENTITY): void {
        this.navigatePassParam('/app/admin/request-type-edit', { id: item.id }, { item: JSON.stringify(item) });
    }

    onDelete(item: TSDB_REQTYPE_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.reqTypeName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve){
                        item.recordStatus = '0';
                        this._requestTypeService.TSDB_REQTYPE_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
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
                        this._requestTypeService.TSDB_REQTYPE_Del(item.id)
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

    onApprove(item: TSDB_REQTYPE_ENTITY): void {

    }

    onViewDetail(item: TSDB_REQTYPE_ENTITY): void {
        this.navigatePassParam('/app/admin/request-type-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onResetSearch(): void {
        this.filterInput = new TSDB_REQTYPE_ENTITY();
        this.changePage(0);
    }
}
