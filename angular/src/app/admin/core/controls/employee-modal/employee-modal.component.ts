import { ViewEncapsulation, Injector, Component, Input } from "@angular/core";
import { TSDB_EMPLOYEE_ENTITY, TSDB_EmployeeServiceProxy, TSDB_UNIT_ENTITY, TSDB_UnitServiceProxy } from "@shared/service-proxies/service-proxies";
import { finalize } from "rxjs/operators";
import { AuthStatusConsts } from "../../ultils/consts/AuthStatusConsts";
import { RecordStatusConsts } from "../../ultils/consts/RecordStatusConsts";
import { PopupBaseComponent } from "../../ultils/popup-base.component";

@Component({
    selector: "employee-modal",
    templateUrl: "./employee-modal.component.html",
    encapsulation: ViewEncapsulation.None
})
export class EmployeeModalComponent extends PopupBaseComponent<TSDB_EMPLOYEE_ENTITY> {

    constructor(injector: Injector,
        private employeeService: TSDB_EmployeeServiceProxy,
        private unitService: TSDB_UnitServiceProxy,
    ) {
        super(injector);
        this.filterInput = new TSDB_EMPLOYEE_ENTITY();
        this.keyMember = 'id';
        this.filterInput.authStatus = AuthStatusConsts.Approve;
        this.filterInput.recordStatus = RecordStatusConsts.Active;
        this.filterInput.maxResultCount = 100;

        this.initCombobox();
    }
    @Input() labelTitle: string = this.l('EmployeeModalTitle')

    @Input() showEmployeeCode: boolean = true

    @Input() showColKhuVuc: boolean = true
    @Input() showColChiNhanh: boolean = true
    @Input() showColPGD: boolean = true
    @Input() showColEmployeeName: boolean = true

    units: TSDB_UNIT_ENTITY[];
    lstEmployee: TSDB_EMPLOYEE_ENTITY[];

    initCombobox() {
        let filterUnits = new TSDB_UNIT_ENTITY();
        filterUnits.maxResultCount = 500;
        filterUnits.skipCount = 0;

        this.unitService.TSDB_UNIT_Search(filterUnits).subscribe(response => {
            this.units = response.items;
            this.updateParentView();
        });

        let filter = new TSDB_EMPLOYEE_ENTITY();
        filter.recordStatus = RecordStatusConsts.Active;
        filter.authStatus = AuthStatusConsts.Approve;
        filter.maxResultCount = 500;
        this.employeeService.TSDB_EMPLOYEE_Search(filter).subscribe(result => {
            if (result) {
                this.lstEmployee = result.items;
                this.updateView();
            }
            this.updateView();
        });
    }

    async getResult(checkAll: boolean = false): Promise<any> {
        this.setSortingForFilterModel(this.filterInputSearch);

        if (checkAll) {
            this.filterInputSearch.maxResultCount = 500;
        }

        var result = await this.employeeService.TSDB_EMPLOYEE_Search(this.filterInputSearch)
            .pipe(finalize(() => this.hideTableLoading())).toPromise();

        if (checkAll) {
            this.selectedItems = result.items;
        }
        else {
            this.dataTable.records = result.items;
            this.filterInputSearch.totalCount = result.totalCount;
            this.dataTable.totalRecordsCount = result.totalCount;
        }

        return result;
    }
}