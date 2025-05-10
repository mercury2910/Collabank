import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ReasonServiceProxy, TSDB_REASON_ENTITY, UltilityServiceProxy, TSDB_ACTION_ENTITY, TSDB_ActionServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './reason-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ReasonEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_REASON_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private reasonService: TSDB_ReasonServiceProxy,
        private actionService: TSDB_ActionServiceProxy,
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

    inputModel: TSDB_REASON_ENTITY = new TSDB_REASON_ENTITY();
    filterInput: TSDB_REASON_ENTITY;
    actionItems: TSDB_ACTION_ENTITY[];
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
                this.appToolbar.setRole('Reason', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('Reason', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getReason();
                break;
            case EditPageState.viewDetail:
                this.appToolbar.setRole('Reason', false, false, false, false, false, false, true, false);
                this.appToolbar.setEnableForViewDetailPage();
                this.getReason();
                break;
        }
        this.initComboboxs();
        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    initComboboxs() {
        let filterAction = new TSDB_ACTION_ENTITY();
        filterAction.maxResultCount = 10000;
        filterAction.skipCount = 0;
        filterAction.authStatus = "A";
        filterAction.recordStatus = "1";

        this.actionService.TSDB_ACTION_Search(filterAction).pipe(timeout(5000)).subscribe(response => {
            if (response.items) {
                this.actionItems = response.items;
            }
            else this.actionItems = [];
            this.updateView();
        },
        error => {
            this.showErrorMessage(error.message);
        });
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getReason() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.reasonService.TSDB_REASON_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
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

        if ((this.editForm as any).form.invalid || !this.inputModel.actionId) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }
        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (!this.inputModel.id) {
                this.reasonService.TSDB_REASON_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.inputModel.id = response['id'];
                            // this.getReason();
                            this.addNewSuccess();

                            if (this.isApproveFunct) {
                                this.reasonService.TSDB_REASON_App(response['id'])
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
                        this.inputModel = new TSDB_REASON_ENTITY();
                        this.inputModel.recordStatus = RecordStatusConsts.Active;
                        this.isShowError = false;
                        this.updateView();
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
            else {
                this.reasonService.TSDB_REASON_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.reasonService.TSDB_REASON_App(this.inputModel.id)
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
                        }
                        this.updateView();
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
        }
    }

    goBack() {
        this.navigatePassParam('/app/admin/reason', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_REASON_ENTITY): void {
    }
    onDelete(item: TSDB_REASON_ENTITY): void {
    }
    onApprove(item: TSDB_REASON_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.reasonName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.reasonService.TSDB_REASON_App(this.inputModel.id)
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

    onViewDetail(item: TSDB_REASON_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    onChangeActionName(event){
        if (event) {
            this.inputModel.actionName = event.actionName;
            this.inputModel.actionId = +event.id;
            this.updateView();
        }
    }
}
