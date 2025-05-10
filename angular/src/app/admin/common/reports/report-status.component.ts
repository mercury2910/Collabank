import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit } from "@angular/core";
import { TSDB_StatusServiceProxy, TSDB_STATUS_ENTITY, AsposeServiceProxy, TSDB_CLUSTER_ENTITY, TSDB_ClusterServiceProxy, TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_ReportServiceProxy } from "@shared/service-proxies/service-proxies";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { timeout } from "rxjs/operators";
import * as moment from "moment";
import { forkJoin } from 'rxjs';
import { DatePipe } from "@angular/common";

@Component({
    templateUrl: './report-status.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
    providers: [DatePipe]
})

export class ReportStatusComponent extends DefaultComponentBase implements OnInit, AfterViewInit {

    constructor(injector: Injector,
        private asposeService: AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private clusterService: TSDB_ClusterServiceProxy,
        private statusService: TSDB_StatusServiceProxy,
        private employeeService: TSDB_EmployeeServiceProxy,
        private unitService: TSDB_UnitServiceProxy,
        private reportService: TSDB_ReportServiceProxy,
        public datepipe: DatePipe,
    ) {
        super(injector);
        this.initFilter();
    }

    statusItems: TSDB_STATUS_ENTITY[];
    clusterItems: TSDB_CLUSTER_ENTITY[];
    employeeItems: TSDB_EMPLOYEE_ENTITY[];
    unitItems: TSDB_UNIT_ENTITY[];
    reportTypeItems: any = [{ id: '0', reportTypeName: "Tổng quan" }, { id: '1', reportTypeName: "Theo CBLĐ" }, { id: '2', reportTypeName: "Theo đơn vị yêu cầu" }];

    reportType: string;
    statusId: string;
    clusterId: string;
    reqUnitId: string;
    employeeId: string;
    execTimeMin: moment.Moment = null;
    execTimeMax: moment.Moment = null;
    showEmployee: boolean = true;
    showUnit: boolean = true;

    initDefaultFilter() {
    }

    async initCombobox() {
        let filterUnit = new TSDB_UNIT_ENTITY();
        filterUnit.maxResultCount = 10000;
        filterUnit.skipCount = 0;
        filterUnit.authStatus = "A";
        filterUnit.recordStatus = "1";

        let filterCluster = new TSDB_CLUSTER_ENTITY();
        filterCluster.maxResultCount = 500;
        filterCluster.skipCount = 0;
        filterCluster.authStatus = "A";
        filterCluster.recordStatus = "1";

        let filterStatus = new TSDB_STATUS_ENTITY();
        filterStatus.maxResultCount = 500;
        filterStatus.skipCount = 0;
        filterStatus.authStatus = "A";
        filterStatus.recordStatus = "1";

        let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
        filterEmployee.maxResultCount = 500;
        filterEmployee.skipCount = 0;
        filterEmployee.authStatus = "A";
        filterEmployee.recordStatus = "1";

        try {
            let unitObservable = this.unitService.TSDB_UNIT_Search(filterUnit);
            let clusterObservable = this.clusterService.TSDB_CLUSTER_Search(filterCluster);
            let statusObservable = this.statusService.TSDB_STATUS_Search(filterStatus);
            let employeeObservable = this.employeeService.TSDB_EMPLOYEE_Search(filterEmployee);
            let [unitResponse, clusterResponse, statusResponse, employeeResponse] = await forkJoin([unitObservable, clusterObservable, statusObservable, employeeObservable]).pipe(timeout(5000)).toPromise();

            if (unitResponse.items) {
                this.unitItems = unitResponse.items;
                let allValue: any = {
                    id: '',
                    unitName: this.l('All'),
                };
                this.unitItems.unshift(allValue);
                console.log("this.unitItems", this.unitItems);

            } else this.unitItems = [];

            if (clusterResponse.items) {
                this.clusterItems = clusterResponse.items;
                console.log("this.clusterItems", this.clusterItems);
                let allValue: any = {
                    id: '',
                    clusterName: this.l('All'),
                };
                this.clusterItems.unshift(allValue);
            } else this.clusterItems = [];

            if (statusResponse.items) {
                this.statusItems = statusResponse.items;
                console.log("this.statusItems", this.statusItems);
                let allValue: any = {
                    id: '',
                    statusName: this.l('All'),
                };
                this.statusItems.unshift(allValue);
            } else this.statusItems = [];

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

        this.updateView();
    }

    ngOnInit(): void {
        this.initCombobox();
        this.reportType = '0';
        this.updateView();
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
    }

    showError: boolean = false;
    exportToExcel() {
        if (!this.execTimeMin || !this.execTimeMax) {
            this.showError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        const execTimeMinFormatted = this.execTimeMin ? this.datepipe.transform(this.execTimeMin, 'yyyy-MM-ddTHH:mm:ss') + 'Z' : '';
        const execTimeMaxFormatted = this.execTimeMax ? this.datepipe.transform(this.execTimeMax, 'yyyy-MM-ddTHH:mm:ss') + 'Z' : '';

        this.reportService.TSDB_Report_Status(this.reportType, this.statusId, this.clusterId, this.reqUnitId, this.employeeId, execTimeMinFormatted, execTimeMaxFormatted).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });

        this.showSuccessMessage("Xuất báo cáo thành công");
    }

    async onChangeCluster(event) {
        if (event) {
            this.clusterId = event.id;

            let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
            filterEmployee.maxResultCount = 500;
            filterEmployee.skipCount = 0;
            filterEmployee.authStatus = "A";
            filterEmployee.recordStatus = "1";
            filterEmployee.clusterId = event.id;

            let filterUnit = new TSDB_UNIT_ENTITY();
            filterUnit.maxResultCount = 10000;
            filterUnit.skipCount = 0;
            filterUnit.authStatus = "A";
            filterUnit.recordStatus = "1";
            filterUnit.clusterId = event.id;

            try {
                let unitObservable = this.unitService.TSDB_UNIT_Search(filterUnit);
                let employeeObservable = this.employeeService.TSDB_EMPLOYEE_Search(filterEmployee);
                let [unitResponse, employeeResponse] = await forkJoin([unitObservable, employeeObservable]).pipe(timeout(5000)).toPromise();

                if (unitResponse.items) {
                    this.unitItems = unitResponse.items;
                    console.log("this.unitItems", this.unitItems);
                    let allValue: any = {
                        id: '',
                        unitName: this.l('All'),
                    };
                    this.unitItems.unshift(allValue);
                } else this.unitItems = [];

                if (employeeResponse.items) {
                    this.employeeItems = employeeResponse.items;
                    console.log("this.employeeItems", this.employeeItems);
                    let allValue: any = {
                        id: '',
                        employeeName: this.l('All'),
                    };
                    this.employeeItems.unshift(allValue);
                } else this.employeeItems = [];
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }

            this.updateView();
        }
    }

    onChangeReportType(event) {
        if (event) {
            this.reportType = event.id;
            console.log("event.id", event.id);
            if (event.id == '0') {
                this.showEmployee = false;
                this.showUnit = false;
            } else if (event.id == '1') {
                this.showEmployee = true;
                this.showUnit = false;
            } else if (event.id == '2') {
                this.showEmployee = false;
                this.showUnit = true;
            }

            this.updateView();
        }
    }
}
