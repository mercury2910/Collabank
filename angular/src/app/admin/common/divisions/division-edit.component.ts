import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_LocationServiceProxy, TSDB_LOCATION_ENTITY, CM_BRANCH_ENTITY, BranchServiceProxy, UltilityServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';

@Component({
    templateUrl: './division-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class DivisionEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_LOCATION_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private branchService: BranchServiceProxy,
        private divisionService: TSDB_LocationServiceProxy
    ) {
        super(injector);
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
        this.initComboboxs();
        // console.log(this);
    }

    @ViewChild('editForm') editForm: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_LOCATION_ENTITY = new TSDB_LOCATION_ENTITY();
    filterInput: TSDB_LOCATION_ENTITY;
    isApproveFunct: boolean;

    // branchs: CM_BRANCH_ENTITY[];


    get disableInput(): boolean {
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('Location', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('Location', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getDivision();
                break;
            case EditPageState.viewDetail:
                this.appToolbar.setRole('Location', false, false, false, false, false, false, true, false);
                this.appToolbar.setEnableForViewDetailPage();
                this.getDivision();
                break;
        }

        this.appToolbar.setUiAction(this);


    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    initComboboxs() {
        // this.branchService.cM_BRANCH_Search(this.getFillterForCombobox()).subscribe(response => {
        //     this.branchs = response.items;
        //     this.updateView();
        // })
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
        console.log("isApproveFunct: ", this.isApproveFunct);
    }

    // onSelectBranch(branch: CM_BRANCH_ENTITY) {
    //     if (branch) {
    //         this.inputModel.brancH_NAME = branch.brancH_NAME;
    //         this.inputModel.brancH_ID = branch.brancH_ID;
    //         this.inputModel.brancH_CODE = branch.brancH_CODE;
    //         setTimeout(() => {
    //             this.updateView();
    //         })
    //     }
    // }

    getDivision() {
        this.divisionService.TSDB_LOCATION_ById(this.inputModel.id).subscribe(response => {
            this.inputModel = response;
            if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                this.appToolbar.setButtonApproveEnable(false);
            }
            this.updateView();
        });
    }

    // onBranchFocusOut(id) {
    //     if (!id) {
    //         this.inputModel.brancH_ID = undefined;
    //         this.inputModel.brancH_CODE = undefined;
    //         this.inputModel.brancH_NAME = undefined;
    //         setTimeout(() => {
    //             this.updateView();
    //         })
    //     }
    // }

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
            console.log("isApproveFunct: ", this.isApproveFunct);
            if (!this.inputModel.id) {
                this.divisionService.TSDB_LOCATION_Ins(this.inputModel).pipe(finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['ErrorDesc']);
                        }
                        else {
                            this.inputModel.id = response['id'];
                            this.getDivision();
                            this.addNewSuccess();
                            if (this.isApproveFunct) {
                                this.divisionService.TSDB_LOCATION_App(response['id'])
                                    .pipe(finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        console.log('Check Approve', response);
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                    });
                                this.updateView();
                            }
                        }
                        this.updateView();
                    });
            }
            else {
                this.divisionService.TSDB_LOCATION_Upd(this.inputModel).pipe(finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['ErrorDesc']);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                console.log('Check Approve');
                                this.divisionService.TSDB_LOCATION_App(this.inputModel.id)
                                    .pipe(finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (!response['id']) {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                        else {
                                            this.inputModel.authStatus = AuthStatusConsts.Approve;
                                            this.appToolbar.setButtonApproveEnable(false);
                                            this.updateView();
                                        }
                                    });
                            }
                            else {
                                this.inputModel.authStatus = AuthStatusConsts.NotApprove;
                                this.updateView();
                            }
                        }
                    });
            }
        }
    }

    goBack() {
        this.navigatePassParam('/app/admin/location', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_LOCATION_ENTITY): void {
    }
    onDelete(item: TSDB_LOCATION_ENTITY): void {
    }
    onApprove(item: TSDB_LOCATION_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        var currentUserName = this.appSession.user.userName;
        if (currentUserName == this.inputModel.makerId) {
            this.showErrorMessage(this.l('ApproveFailed'));
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.locationName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.divisionService.TSDB_LOCATION_App(this.inputModel.id)
                        .pipe(finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (response.result != '0') {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.approveSuccess();
                            }
                        });
                }
            }
        );
    }

    onViewDetail(item: TSDB_LOCATION_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

}
