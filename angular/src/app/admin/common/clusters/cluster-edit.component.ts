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
import { forkJoin } from 'rxjs';

@Component({
    templateUrl: './cluster-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ClusterEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_CLUSTER_ENTITY>, AfterViewInit {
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

    allCheckedUnit: boolean = false;
    allCheckedEmployee: boolean = false;
    checkedUnits: boolean[] = [];
    checkedEmployees: boolean[] = [];
    units: TSDB_UNIT_ENTITY[] = [];
    employees: TSDB_EMPLOYEE_ENTITY[] = [];

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('ProcessStep', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('ProcessStep', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getCluster();
                this.initComboboxs()
                break;
        }

        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    async initComboboxs() {
        if (this.editPageState != EditPageState.add) {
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
        if (this.isApproveFunct == undefined) {
            this.showErrorMessage(this.l('PageLoadUndone'));
            return;
        }

        if ((this.editForm as any).form.invalid) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        this.saving = true;
        this.inputModel.makerId = this.appSession.user.userName;
        for (let i = 0; i < this.units.length; i++) {
            if (this.inputModel.unitIds) {
                this.inputModel.unitIds.push(+this.units[i].id);
            }
            else {
                this.inputModel.unitIds = [+this.units[i].id];
            }
        }
        for (let i = 0; i < this.employees.length; i++) {
            if (this.inputModel.employeeIds) {
                this.inputModel.employeeIds.push(+this.employees[i].id);
            }
            else {
                this.inputModel.employeeIds = [+this.employees[i].id];
            }
        }

        if (!this.inputModel.id) {
            this.clusterService.TSDB_CLUSTER_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                .subscribe((response) => {
                    if (!response['id']) {
                        this.showErrorMessage(response['errorDesc']);
                    }
                    else {
                        this.inputModel.id = response['id'];
                        this.addNewSuccess();
                        if (this.isApproveFunct) {
                            this.clusterService.TSDB_CLUSTER_App(response['id'])
                                .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                .subscribe((response) => {
                                    if (!response['id']) {
                                        this.showErrorMessage(response.errorDesc);
                                    }
                                },
                                error => {
                                    this.showErrorMessage(error.message);
                                });
                            this.updateView();
                        }
                    }
                    this.inputModel = new TSDB_CLUSTER_ENTITY();
                    this.inputModel.recordStatus = RecordStatusConsts.Active;
                    this.isShowError = false;
                    this.units = [];
                    this.employees = [];
                    this.updateView();
                    return;
                },
                error => {
                    this.showErrorMessage(error.message);
                });
        }
        else {
            this.clusterService.TSDB_CLUSTER_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                .subscribe((response) => {
                    if (!response['id']) {
                        this.showErrorMessage(response['errorDesc']);
                    }
                    else {
                        this.updateSuccess();
                        if (!this.isApproveFunct) {
                            this.clusterService.TSDB_CLUSTER_App(this.inputModel.id)
                                .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                .subscribe((response) => {
                                    if (!response['id']) {
                                        this.showErrorMessage(response.errorDesc);
                                    }
                                    else {
                                        this.inputModel.authStatus = AuthStatusConsts.Approve;
                                        this.appToolbar.setButtonApproveEnable(false);
                                        this.updateView();
                                    }
                                },
                                error => {
                                    this.showErrorMessage(error.message);
                                });
                        }
                        else {
                            this.inputModel.authStatus = AuthStatusConsts.NotApprove;
                            this.updateView();
                        }
                    }
                },
                error => {
                    this.showErrorMessage(error.message);
                });
        }
        
        return;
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

    onSelectUnit(event) {
        if (event) {
            if (this.units.length > 0) {
                console.log("this.units test 1");
                for (let i = 0; i < event.length; i++) {
                    let isExist = this.units.find(x => x.id == event[i].id);
                    if (!isExist) {
                        this.units.push(event[i]);
                        this.checkedUnits.push(false);
                    }
                }
            }
            else {
                console.log("this.units test 2");
                for (let i = 0; i < event.length; i++) {
                    this.units.push(event[i]);
                    this.checkedUnits.push(false);
                }
            }
            this.updateView();
        }
    }

    onSelectEmployee(event) {
        if (event) {
            if (this.employees.length > 0) {
                console.log("this.employees test 1");
                for (let i = 0; i < event.length; i++) {
                    let isExist = this.employees.find(x => x.id == event[i].id);
                    if (!isExist) {
                        this.employees.push(event[i]);
                        this.checkedEmployees.push(false);
                    }
                }
            }
            else {
                console.log("this.employees test 2");
                for (let i = 0; i < event.length; i++) {
                    this.employees.push(event[i]);
                    this.checkedEmployees.push(false);
                }
            }

            this.updateView();
        }
    }

    deleteUnit(){
        if (this.allCheckedUnit) {
            this.units = [];
            this.checkedUnits = [];
            this.allCheckedUnit = false;
            this.updateView();
            return;
        }

        let checkUnits = this.units.filter((_, index) => !this.checkedUnits[index]);
        this.units = checkUnits;
        
        let filteredCheckedUnits = this.checkedUnits.filter(value => !value);
        this.checkedUnits = filteredCheckedUnits;
        this.updateView();
    }

    deleteEmployee(){
        if (this.allCheckedEmployee) {
            this.employees = [];
            this.checkedEmployees = [];
            this.allCheckedEmployee = false;
            this.updateView();
            return;
        }

        let checkedEmployees = this.employees.filter((_, index) => !this.checkedEmployees[index]);
        this.employees = checkedEmployees;
        
        let filteredCheckedEmployees = this.checkedEmployees.filter(value => !value);
        this.checkedEmployees = filteredCheckedEmployees;
        this.updateView();
    }

    onAllCheckedUnitChange(event) {
        if (event) {
            this.allCheckedUnit = event;
            this.checkedUnits = this.checkedUnits.map(() => true);
            this.updateView();
        }
    }

    onAllCheckedEmployeeChange(event) {
        if (event) {
            this.allCheckedEmployee = event;
            this.checkedEmployees = this.checkedEmployees.map(() => true);
            this.updateView();
        }
    }
}
