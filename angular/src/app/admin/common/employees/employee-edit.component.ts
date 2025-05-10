import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_EmployeeServiceProxy, TSDB_EMPLOYEE_ENTITY, CM_BRANCH_ENTITY, CM_DEPARTMENT_ENTITY, DepartmentServiceProxy, BranchServiceProxy, UltilityServiceProxy, TSDB_UNIT_ENTITY, TSDB_UnitServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { DepartmentModalComponent } from '@app/admin/core/controls/dep-modal/department-modal.component';
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './employee-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})

export class EmployeeEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_EMPLOYEE_ENTITY>, AfterViewInit {

    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private departmentService: DepartmentServiceProxy,
        private branchService: BranchServiceProxy,
        private employeeService: TSDB_EmployeeServiceProxy,
        private route: ActivatedRoute,
        private unitService: TSDB_UnitServiceProxy,
    ) {
        super(injector);
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
        this.inputModel.branchId = this.appSession.user.subbrId;
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('depModal') depModal: DepartmentModalComponent;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    branchs: CM_BRANCH_ENTITY[];
    units: TSDB_UNIT_ENTITY[];

    inputModel: TSDB_EMPLOYEE_ENTITY = new TSDB_EMPLOYEE_ENTITY();
    filterInput: TSDB_EMPLOYEE_ENTITY;
    isApproveFunct: boolean;

    branchType : string;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('Employee', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('Employee', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getEmployee();
                break;
            case EditPageState.viewDetail:
                this.appToolbar.setRole('Employee', false, false, false, false, false, false, true, false);
                this.appToolbar.setEnableForViewDetailPage();
                this.getEmployee();
                break;
        }
        this.initComboboxs();
        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    async initComboboxs() {
        var filterCombobox = this.getFillterForCombobox();
        try {
            this.branchs = (await this.branchService.cM_BRANCH_Search(filterCombobox).pipe(timeout(5000)).toPromise()).items;
            if (this.branchs){
                if (this.editPageState == EditPageState.add){
                    let branch = this.branchs.firstOrDefault(undefined);
                    this.inputModel.branchId = branch.brancH_ID;
                    this.branchType = branch.brancH_TYPE;
                }
                else {
                    for(let branch of this.branchs){
                        if(branch.brancH_NAME == this.inputModel.branchName){
                            this.inputModel.branchId = branch.brancH_ID;
                        }
                    }
                }
            }
        } catch (error) {
            console.log(error);
        }
        
        let filterUnits = new TSDB_UNIT_ENTITY();
        filterUnits.maxResultCount = 10000;
        filterUnits.skipCount = 0;

        try {
            const response = await this.unitService.TSDB_UNIT_Search(filterUnits).pipe(timeout(5000)).toPromise();
            const items = response.items;
            if (items) {
                this.units = items;
            }
        }
        catch (error) {
            console.log(error);
        }

        this.updateView();
    }

    getEmployee() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.employeeService.TSDB_EMPLOYEE_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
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

    onChangeBranch(branch: CM_BRANCH_ENTITY) {
        if(branch.brancH_TYPE != 'HS'){
            this.inputModel.depId = undefined;
            this.inputModel.depName = undefined;
        }
        if(branch){
            this.branchType = branch.brancH_TYPE;
        }
        else{
            this.branchType = this.appSession.user.branch.brancH_TYPE;
        }
        this.depModal.filterInput.brancH_ID = (branch || { branchID: this.appSession.user.subbrId } as any).brancH_ID;
        this.depModal.dataTable.records = [];
        this.depModal.updateView();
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
        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (!this.inputModel.id) {
                this.employeeService.TSDB_EMPLOYEE_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response.errorDesc);
                        }
                        else {
                            this.addNewSuccess();
                            if (!this.isApproveFunct) {
                                this.employeeService.TSDB_EMPLOYEE_App(response.id)
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                    },
                                    error => {
                                        this.showErrorMessage(error.message);
                                    });
                            }
                        }
                        this.inputModel = new TSDB_EMPLOYEE_ENTITY();
                        this.inputModel.recordStatus = RecordStatusConsts.Active;
                        this.isShowError = false;
                        this.updateView();
                        return;
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
            else {
                this.employeeService.TSDB_EMPLOYEE_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response.errorDesc);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.employeeService.TSDB_EMPLOYEE_App(this.inputModel.id)
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                        else {
                                            this.inputModel.authStatus = AuthStatusConsts.Approve;
                                            this.appToolbar.setButtonApproveEnable(false);
                                        }
                                    },
                                    error => {
                                        this.showErrorMessage(error.message);
                                    });
                            }
                            else {
                                this.inputModel.authStatus = AuthStatusConsts.NotApprove;
                            }
                            this.updateView();
                        }
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
        }
    }

    goBack() {
        this.navigatePassParam('/app/admin/employee', null, undefined);
    }

    onAdd(): void {
    }

    onUpdate(item: TSDB_EMPLOYEE_ENTITY): void {
    }

    onDelete(item: TSDB_EMPLOYEE_ENTITY): void {
    }

    onApprove(item: TSDB_EMPLOYEE_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.employeeName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.employeeService.TSDB_EMPLOYEE_App(this.inputModel.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (!response['id']) {
                                console.log("response", response);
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

    onSelectDepartment(dep: CM_DEPARTMENT_ENTITY) {
        this.inputModel.depId = dep.deP_ID;
        this.inputModel.depName = dep.deP_NAME;
    }

    onViewDetail(item: TSDB_EMPLOYEE_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }
}
