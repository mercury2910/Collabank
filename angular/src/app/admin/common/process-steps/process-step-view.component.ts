import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ProcessStepServiceProxy, TSDB_PROCESS_STEP_ENTITY, UltilityServiceProxy, TSDB_PROCESS_STEP_ACTION_ENTITY, TSDB_ProcessStepActionServiceProxy, TSDB_ActionServiceProxy, TSDB_ACTION_ENTITY, TSDB_StatusServiceProxy, TSDB_STATUS_ENTITY } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';

@Component({
    templateUrl: './process-step-view.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ProcessStepViewComponent extends ListComponentBase<TSDB_PROCESS_STEP_ACTION_ENTITY> implements OnInit, IUiAction<TSDB_PROCESS_STEP_ACTION_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private processStepService: TSDB_ProcessStepServiceProxy,
        private actionService: TSDB_ActionServiceProxy,
        private statusService: TSDB_StatusServiceProxy,
        private processStepActionService: TSDB_ProcessStepActionServiceProxy,
        private route: ActivatedRoute,
    ) {
        super(injector);
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('actionName') actionName: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_PROCESS_STEP_ENTITY = new TSDB_PROCESS_STEP_ENTITY();
    filterInput: TSDB_PROCESS_STEP_ACTION_ENTITY = new TSDB_PROCESS_STEP_ACTION_ENTITY();
    isApproveFunct: boolean;

    get disableInput(): boolean {
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    actionAndStatus: TSDB_PROCESS_STEP_ACTION_ENTITY[] = [];
    checkProcessInvalid: boolean = false; 
    isShowRadius: boolean = false;
    actionItems: TSDB_ACTION_ENTITY[];
    statusItems: TSDB_STATUS_ENTITY[];

    ngOnInit(): void {
        this.appToolbar.setRole('ProcessStep', false, false, false, false, false, false, true, false);
        this.appToolbar.setEnableForViewDetailPage();
        this.getProcessStep();
        this.initComboboxs();
        this.appToolbar.setUiAction(this);

        setTimeout(()=>{this.filterInputSearch=this.filterInputSearch,this.search()}, 1000);
    }

    ngAfterViewInit(): void {
        this.setupValidationMessage();
    }

    async initComboboxs() {
        let filterAction = new TSDB_ACTION_ENTITY();
        filterAction.maxResultCount = 10000;
        filterAction.skipCount = 0;
        filterAction.authStatus = "A";
        filterAction.recordStatus = "1";

        let filterStatus = new TSDB_STATUS_ENTITY();
        filterStatus.maxResultCount = 10000;
        filterStatus.skipCount = 0;
        filterStatus.authStatus = "A";
        filterStatus.recordStatus = "1";

        try {
            let [actionItems, statusItems] = await forkJoin([this.actionService.TSDB_ACTION_Search(filterAction), this.statusService.TSDB_STATUS_Search(filterStatus)]).pipe(timeout(5000)).toPromise();
            if (actionItems.items) {
                this.actionItems = actionItems.items;
            } else this.actionItems = [];

            if (statusItems.items) {
                this.statusItems = statusItems.items;
            } else this.statusItems = [];
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        this.updateView();
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getProcessStep() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.processStepService.TSDB_PROCESS_STEP_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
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
    }

    saveInput() {
        if (this.isApproveFunct == undefined) {
            this.showErrorMessage(this.l('PageLoadUndone'));
            return;
        }

        if (this.actionAndStatus.length > 0) {
            for (let i = 0; i < this.actionAndStatus.length; i++) {
                if (!this.actionAndStatus[i].statusId || !this.actionAndStatus[i].actionId || !this.actionAndStatus[i].postStatusId) {
                    this.checkProcessInvalid = true;
                    break;
                }
                else this.checkProcessInvalid = false;
            }
        }

        if ((this.editForm as any).form.invalid || !this.inputModel.initialStatusId || this.checkProcessInvalid) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (!this.inputModel.id) {
                this.inputModel.actionAndStatus = this.actionAndStatus;
                this.processStepService.TSDB_PROCESS_STEP_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.inputModel.id = response['id'];
                            // this.getProcessStep();
                            this.addNewSuccess();

                            if (this.isApproveFunct) {
                                this.processStepService.TSDB_PROCESS_STEP_App(response['id'])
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
                        this.isShowRadius = false;
                        this.inputModel = new TSDB_PROCESS_STEP_ENTITY();
                        this.inputModel.recordStatus = RecordStatusConsts.Active;
                        this.actionAndStatus = [];
                        this.isShowError = false;
                        this.checkProcessInvalid = false;
                        this.updateView();
                        return;
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
            else {
                this.processStepService.TSDB_PROCESS_STEP_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.processStepService.TSDB_PROCESS_STEP_App(this.inputModel.id)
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
        return;
    }

    goBack() {
        this.navigatePassParam('/app/admin/process-step', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_PROCESS_STEP_ACTION_ENTITY): void {
    }
    onDelete(item: TSDB_PROCESS_STEP_ACTION_ENTITY): void {
    }
    onApprove(item: TSDB_PROCESS_STEP_ACTION_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.stepName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.processStepService.TSDB_PROCESS_STEP_App(this.inputModel.id)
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

    onViewDetail(item: TSDB_PROCESS_STEP_ACTION_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    search(): void {
        this.showTableLoading();
        this.filterInputSearch = this.filterInput;
        this.setSortingForFilterModel(this.filterInputSearch);

        if (this.inputModel.id != undefined) {
            this.filterInputSearch.stepId = this.inputModel.id;
        }

        this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Search(this.filterInputSearch)
            .pipe(timeout(5000), finalize(() => this.hideTableLoading()))
            .subscribe(result => {
                this.dataTable.records = result.items;
                this.dataTable.totalRecordsCount = result.totalCount;
                this.filterInputSearch.totalCount = result.totalCount;
                this.updateView();
            },
            error => {
                this.showErrorMessage(error.message);
            });
    }

    onRequiredPositionChange(event) {
        if (event) {
            this.inputModel.requiredPosition = event;
            this.isShowRadius = true;
            this.updateView();
        }
        else {
            this.isShowRadius = false;
        }
    }
}
