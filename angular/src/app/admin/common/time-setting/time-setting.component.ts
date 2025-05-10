import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { Injector, Component, OnInit, ViewEncapsulation, AfterViewInit, ViewChild } from "@angular/core";
import { TSDB_StatusServiceProxy, TSDB_STATUS_ENTITY, AsposeServiceProxy, TSDB_CLUSTER_ENTITY, TSDB_ClusterServiceProxy, TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_ReportServiceProxy } from "@shared/service-proxies/service-proxies";
import { IUiAction } from "@app/ultilities/ui-action";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { FileDownloadService } from "@shared/utils/file-download.service";
import { finalize, timeout } from "rxjs/operators";
import * as moment from "moment";
import { forkJoin } from 'rxjs';
import { DatePipe } from "@angular/common";

@Component({
    templateUrl: './time-setting.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
    providers: [DatePipe]
})

export class TimeSettingComponent extends DefaultComponentBase implements OnInit, AfterViewInit {

    constructor(injector: Injector,
        private asposeService: AsposeServiceProxy,
        private fileDownloadService: FileDownloadService,
        private clusterService: TSDB_ClusterServiceProxy,
        private employeeService: TSDB_EmployeeServiceProxy,
        private reportService: TSDB_ReportServiceProxy,
        public datepipe: DatePipe,
    ) {
        super(injector);
        this.initFilter();
    }

    clusterItems: TSDB_CLUSTER_ENTITY[];
    employeeItems: TSDB_EMPLOYEE_ENTITY[];

    clusterId: string;
    employeeId: string;
    execTimeMin: moment.Moment = null;
    execTimeMax: moment.Moment = null;

    initDefaultFilter() {
    }

    async initCombobox() {

        let filterCluster = new TSDB_CLUSTER_ENTITY();
        filterCluster.maxResultCount = 500;
        filterCluster.skipCount = 0;
        filterCluster.authStatus = "A";
        filterCluster.recordStatus = "1";

        let filterEmployee = new TSDB_EMPLOYEE_ENTITY();
        filterEmployee.maxResultCount = 500;
        filterEmployee.skipCount = 0;
        filterEmployee.authStatus = "A";
        filterEmployee.recordStatus = "1";

        try {
            let response = await this.clusterService.TSDB_CLUSTER_Search(filterCluster).pipe(timeout(5000)).toPromise();
            if (response) {
                this.clusterItems = response.items;
                let allValue: any = {
                    id: '',
                    clusterName: this.l('All'),
                };
                this.clusterItems.unshift(allValue);
            } else this.clusterItems = [];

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

        this.updateView();
    }

    ngOnInit(): void {
        this.initCombobox();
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

        this.reportService.TSDB_Report_Avg(this.clusterId, this.employeeId, execTimeMinFormatted, execTimeMaxFormatted).subscribe(x => {
            this.fileDownloadService.downloadTempFile(x);
        });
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

            this.updateView();
        }
    }

    addProcess(){

    }

    deleteProcess(){

    }
    
}
