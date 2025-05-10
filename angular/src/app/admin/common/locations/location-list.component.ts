import { ListComponentBase } from "@app/ultilities/list-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit } from "@angular/core";
import { TSDB_LocationServiceProxy, TSDB_LOCATION_ENTITY, AsposeServiceProxy, ReportInfo, } from "@shared/service-proxies/service-proxies";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import { ReportTypeConsts } from "@app/admin/core/ultils/consts/ReportTypeConsts";
import { AuthStatusConsts } from "@app/admin/core/ultils/consts/AuthStatusConsts";

@Component({
    templateUrl: './location-list.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class LocationListComponent extends ListComponentBase<TSDB_LOCATION_ENTITY> implements IUiAction<TSDB_LOCATION_ENTITY>, OnInit, AfterViewInit {
    filterInput: TSDB_LOCATION_ENTITY = new TSDB_LOCATION_ENTITY();

    constructor(injector: Injector,
        private asposeService : AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private _locationService: TSDB_LocationServiceProxy) {
        super(injector);
        this.initFilter();
    }

    initDefaultFilter() {
    }

    ngOnInit(): void {
        // set ui action
        this.appToolbar.setUiAction(this);
        // set role toolbar
        this.appToolbar.setRole('Location', true, true, false, true, true, true, false, true);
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

        reportInfo.pathName = "/COMMON/BC_DIADIEM.xlsx";
        reportInfo.storeName = "rpt_BC_DIADIEM";

        this.asposeService.getReport(reportInfo).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
    }

    search(): void {
        this.showTableLoading();

        this.setSortingForFilterModel(this.filterInputSearch);

        this._locationService.TSDB_LOCATION_Search(this.filterInputSearch)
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
        this.navigatePassParam('/app/admin/location-add', null, { filterInput: JSON.stringify(this.filterInputSearch) });
    }

    onUpdate(item: TSDB_LOCATION_ENTITY): void {
        this.navigatePassParam('/app/admin/location-edit', { id: item.id }, { item: JSON.stringify(item) });
    }

    onDelete(item: TSDB_LOCATION_ENTITY): void {
        this.message.confirm(
            this.l('DeleteWarningMessage', item.locationName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    if (item.authStatus == AuthStatusConsts.Approve){
                        item.recordStatus = '0';
                        this._locationService.TSDB_LOCATION_Upd(item).pipe(timeout(5000), finalize(() => { this.saving = false; })).subscribe((response) => {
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
                        this._locationService.TSDB_LOCATION_Del(item.id)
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

    onApprove(item: TSDB_LOCATION_ENTITY): void {

    }

    onViewDetail(item: TSDB_LOCATION_ENTITY): void {
        this.navigatePassParam('/app/admin/location-view', { id: item.id }, { item: JSON.stringify(item) });
    }

    onSave(): void {

    }

    onResetSearch(): void {
        this.filterInput = new TSDB_LOCATION_ENTITY();
        this.changePage(0);
    }
}
