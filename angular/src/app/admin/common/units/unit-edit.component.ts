import { Component, Injector, ViewChild, OnInit, ViewEncapsulation, ElementRef, AfterViewInit } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_UnitServiceProxy, TSDB_UNIT_ENTITY, UltilityServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './unit-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class UnitEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_UNIT_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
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

    inputModel: TSDB_UNIT_ENTITY = new TSDB_UNIT_ENTITY();
    filterInput: TSDB_UNIT_ENTITY;
    isApproveFunct: boolean;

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
                this.appToolbar.setRole('Unit', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('Unit', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getUnit();
                break;
            case EditPageState.viewDetail:
                this.appToolbar.setRole('Unit', false, false, false, false, false, false, true, false);
                this.appToolbar.setEnableForViewDetailPage();
                this.getUnit();
                break;
        }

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

    getUnit() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.unitService.TSDB_UNIT_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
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

        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (!this.inputModel.id) {
                this.unitService.TSDB_UNIT_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response.errorDesc);
                        }
                        else {
                            this.addNewSuccess();

                            if (!this.isApproveFunct) {
                                this.unitService.TSDB_UNIT_App(response['id'])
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
                        this.inputModel = new TSDB_UNIT_ENTITY();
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
                this.unitService.TSDB_UNIT_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response.errorDesc);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.unitService.TSDB_UNIT_App(this.inputModel.id)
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
        this.navigatePassParam('/app/admin/unit', null, undefined);
    }

    onAdd(): void {
    }

    onUpdate(item: TSDB_UNIT_ENTITY): void {
    }

    onDelete(item: TSDB_UNIT_ENTITY): void {
    }

    onApprove(item: TSDB_UNIT_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.unitName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.unitService.TSDB_UNIT_App(this.inputModel.id)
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

    onViewDetail(item: TSDB_UNIT_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }
}
