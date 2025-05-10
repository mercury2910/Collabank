import { ViewEncapsulation, Injector, Component, Input } from "@angular/core";
import { TSDB_LOCATION_ENTITY, TSDB_LocationServiceProxy } from "@shared/service-proxies/service-proxies";
import { finalize } from "rxjs/operators";
import { AuthStatusConsts } from "../../ultils/consts/AuthStatusConsts";
import { RecordStatusConsts } from "../../ultils/consts/RecordStatusConsts";
import { PopupBaseComponent } from "../../ultils/popup-base.component";

@Component({
    selector: "location-modal",
    templateUrl: "./location-modal.component.html",
    encapsulation: ViewEncapsulation.None
})
export class LocationModalComponent extends PopupBaseComponent<TSDB_LOCATION_ENTITY> {

    constructor(injector: Injector,
        private locationService: TSDB_LocationServiceProxy,
    ) {
        super(injector);
        this.filterInput = new TSDB_LOCATION_ENTITY();
        this.keyMember = 'id';
        this.filterInput.authStatus = AuthStatusConsts.Approve;
        this.filterInput.recordStatus = RecordStatusConsts.Active;
        this.filterInput.maxResultCount = 100;
    }
    @Input() labelTitle: string = "Tìm kiếm địa điểm"
    @Input() process: any;

    lstLocation: TSDB_LOCATION_ENTITY[];
    locationTypeItems: any = [{ id: '0', locationTypeName: "Tất cả địa điểm" }, { id: '1', locationTypeName: "Hệ thống đề xuất" }];

    locationType: string = '1';

    initCombobox() {
        console.log("initCombobox location modal");
        let filter = new TSDB_LOCATION_ENTITY();
        filter.recordStatus = RecordStatusConsts.Active;
        filter.authStatus = AuthStatusConsts.Approve;
        filter.maxResultCount = 500;
        this.locationService.TSDB_LOCATION_Search(filter).subscribe(result => {
            if (result) {
                this.lstLocation = result.items;
                this.updateView();
            }
            this.updateView();
        });
    }

    ngOnInit(): void {
        this.initCombobox();
        this.locationType = '1';
        this.updateView();
    }

    onChangeLocationType(event) {
        if (event.id) {
            this.locationType = event.id;
            // console.log(event.id);
            this.updateView();
        }
    }

    get disableInput(): boolean {
        if (this.process.reqTypeId && this.process.execUnitId) {
            return false;
        }
        return true;
    }

    async getResult(checkAll: boolean = false): Promise<any> {
        this.setSortingForFilterModel(this.filterInputSearch);

        let result;

        if (this.locationType == '0') {
            // Tat ca dia diem
            if (checkAll) {
                this.filterInputSearch.maxResultCount = 500;
            }

            this.filterInputSearch.address = this.filterInput.address;

            result = await this.locationService.TSDB_LOCATION_Search(this.filterInputSearch)
                .pipe(finalize(() => this.hideTableLoading())).toPromise();
                
            if (checkAll) {
                this.selectedItems = result.items;
            } else {
                this.dataTable.records = result.items;
                this.filterInputSearch.totalCount = result.totalCount;
                this.dataTable.totalRecordsCount = result.totalCount;
            }
        } else {
            // He thong de xuat
            if (!this.disableInput) {
                result = await this.locationService.TSDB_LOCATION_getSuggestion(+this.process.reqTypeId, +this.process.execUnitId)
                    .pipe(finalize(() => this.hideTableLoading())).toPromise();
                if (checkAll) {
                    this.selectedItems = result.items;
                } else {
                    this.dataTable.records = result.items;
                    this.filterInputSearch.totalCount = result.totalCount;
                    this.dataTable.totalRecordsCount = result.totalCount;
                }
            }
            else {
                this.dataTable.records = [];
                this.filterInputSearch.totalCount = 0;
                this.dataTable.totalRecordsCount = 0;
            }
        }
        return result;
    }
}