import { ViewEncapsulation, Injector, Component, Input } from "@angular/core";
import { TSDB_UNIT_ENTITY, TSDB_UnitServiceProxy } from "@shared/service-proxies/service-proxies";
import { finalize } from "rxjs/operators";
import { AuthStatusConsts } from "../../ultils/consts/AuthStatusConsts";
import { RecordStatusConsts } from "../../ultils/consts/RecordStatusConsts";
import { PopupBaseComponent } from "../../ultils/popup-base.component";

@Component({
    selector: "unit-modal",
    templateUrl: "./unit-modal.component.html",
    encapsulation: ViewEncapsulation.None
})
export class UnitModalComponent extends PopupBaseComponent<TSDB_UNIT_ENTITY> {
    constructor(injector: Injector,
        private unitService: TSDB_UnitServiceProxy) {
        super(injector);
        this.filterInput = new TSDB_UNIT_ENTITY();
        this.filterInput.recordStatus = RecordStatusConsts.Active;
        this.filterInput.authStatus = 'A';
        this.filterInput.maxResultCount = 100;

        this.keyMember = 'id';

    }

    // Gắn cờ để có được search tất cả hay không : SearchAllFlag = true
    @Input() searchAllFlag: boolean = true;
    @Input() clusterId: string = "";

    
    @Input() branchTitle: string = this.l('SearchBranchInfo') // branch use title: this.l('Search') + ' ' + this.l('BranchNameUse').toLowerCase()
    @Input() showColPotential: boolean = true
    @Input() showColAuthStatus: boolean = true

    initCombobox(){
        let filter = new TSDB_UNIT_ENTITY();
        if (this.clusterId != "")
            filter.clusterId = this.clusterId;
        filter.recordStatus = RecordStatusConsts.Active;
        filter.authStatus = AuthStatusConsts.Approve;
        filter.maxResultCount = 500;
        this.unitService.TSDB_UNIT_Search(filter).subscribe(result => {
            if (result) {
                this.lstUnit = result.items;
                let allValue: any = {
                    unitCode: '',
                    unitName: this.l('All'),
                    address: ''
                };
                this.lstUnit.unshift(allValue);
                // this.updateView();
            }
            // this.updateView();
        });
    }

    ngOnInit(): void {
        this.initCombobox();
        // this.updateView();
    }

    lstUnit: TSDB_UNIT_ENTITY[];
    async getResult(checkAll: boolean = false): Promise<any> {
        this.setSortingForFilterModel(this.filterInputSearch);

        if (checkAll) {
            this.filterInputSearch.maxResultCount = 500;
        }

        if (this.clusterId != "") {
            this.filterInputSearch.clusterId = this.clusterId;
        }

        this.filterInputSearch.address = this.filterInput.address;

        let result = await this.unitService.TSDB_UNIT_Search(this.filterInputSearch)
            .pipe(finalize(() => this.hideTableLoading())).toPromise();

        if (checkAll) {
            this.selectedItems = result.items;
        }
        else {
            this.dataTable.records = result.items;
            this.dataTable.totalRecordsCount = result.totalCount;
            this.filterInputSearch.totalCount = result.totalCount;
        }
        return result;
    }
}
