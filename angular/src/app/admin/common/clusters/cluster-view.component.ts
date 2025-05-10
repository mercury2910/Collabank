import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ClusterServiceProxy, TSDB_CLUSTER_ENTITY, UltilityServiceProxy, TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { Router, ActivatedRoute } from '@angular/router';
import { Console } from 'console';
import { forkJoin } from 'rxjs';

@Component({
    templateUrl: './cluster-view.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ClusterViewComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_CLUSTER_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private clusterService: TSDB_ClusterServiceProxy,
        private employeeService: TSDB_EmployeeServiceProxy,
        private unitService: TSDB_UnitServiceProxy,
        private route: ActivatedRoute,
    ) {
        super(injector);
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
    }

    @ViewChild('editForm') editForm: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_CLUSTER_ENTITY = new TSDB_CLUSTER_ENTITY();
    filterInput: TSDB_CLUSTER_ENTITY;
    item: TSDB_CLUSTER_ENTITY;
    isApproveFunct: boolean;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    checkedUnits: boolean[] = [];
    checkedEmployees: boolean[] = [];
    units: TSDB_UNIT_ENTITY[] = [];
    employees: TSDB_EMPLOYEE_ENTITY[] = [];

    ngOnInit(): void {
        this.appToolbar.setRole('Cluster', false, false, false, false, false, false, true, false);
        this.appToolbar.setEnableForViewDetailPage();
        this.getCluster();
        this.initComboboxs();

        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    async initComboboxs() {
        let filterUnits = new TSDB_UNIT_ENTITY();
        filterUnits.maxResultCount = 10000;
        filterUnits.skipCount = 0;
        filterUnits.clusterId = this.inputModel.id;

        let filterEmployees = new TSDB_EMPLOYEE_ENTITY();
        filterEmployees.maxResultCount = 10000;
        filterEmployees.skipCount = 0;
        filterEmployees.clusterId = this.inputModel.id;

        try {
            let unitObservable = this.unitService.TSDB_UNIT_Search(filterUnits);
            let employeeObservable = this.employeeService.TSDB_EMPLOYEE_Search(filterEmployees);
            let [unitResponse, employeeResponse] = await forkJoin([unitObservable, employeeObservable]).pipe(timeout(5000)).toPromise();
            let unitItems = unitResponse.items;
            let employeeItems = employeeResponse.items;
            if (unitItems) {
                this.units = unitItems;
                console.log("this.units", this.units);
    
                if (this.units.length > 0) {
                    for (let i = 0; i < this.units.length; i++) {
                        this.checkedUnits.push(false);
                    }
                }
                console.log("this.units", this.units);
            }

            if (employeeItems) {
                this.employees = employeeItems;
                console.log("this.employees", this.employees);
                if (this.employees.length > 0) {
                    for (let i = 0; i < this.employees.length; i++) {
                        this.checkedEmployees.push(false);
                    }
                }
                console.log("this.employees", this.employees);
            }
        } catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getCluster() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.item = JSON.parse(params['item']);
                this.inputModel = this.item;
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.clusterService.TSDB_CLUSTER_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
                    this.inputModel = response;
                    if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                        this.appToolbar.setButtonApproveEnable(false);
                    }
                },
                error => {
                    this.showErrorMessage(error.message);
                });
            }
        });
        this.updateView();
    }

    saveInput() {
        
    }

    goBack() {
        this.navigatePassParam('/app/admin/cluster', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_CLUSTER_ENTITY): void {
    }
    onDelete(item: TSDB_CLUSTER_ENTITY): void {
    }
    onApprove(item: TSDB_CLUSTER_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.clusterName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.clusterService.TSDB_CLUSTER_App(this.inputModel.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (!response['id']) {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.approveSuccess();
                                this.inputModel.authStatus = AuthStatusConsts.Approve;
                                this.appToolbar.setButtonApproveEnable(false);
                                this.updateView();
                            }
                        },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                }
            }
        );
    }

    onViewDetail(item: TSDB_CLUSTER_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }
}
