import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ProcessStepServiceProxy, TSDB_PROCESS_STEP_ENTITY, UltilityServiceProxy, TSDB_PROCESS_STEP_ACTION_ENTITY, TSDB_ProcessStepActionServiceProxy, TSDB_ActionServiceProxy, TSDB_ACTION_ENTITY, TSDB_StatusServiceProxy, TSDB_STATUS_ENTITY } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';

@Component({
    templateUrl: './process-step-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ProcessStepEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_PROCESS_STEP_ENTITY>, AfterViewInit {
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
    @ViewChild('statusName') statusName: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_PROCESS_STEP_ENTITY = new TSDB_PROCESS_STEP_ENTITY();
    filterInput: TSDB_PROCESS_STEP_ENTITY;
    isApproveFunct: boolean = false;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    isShowError = false;

    actionAndStatus: TSDB_PROCESS_STEP_ACTION_ENTITY[] = [];
    allChecked: boolean = false;
    checkeds: boolean[] = [];
    checkUpdate: boolean[] = [];
    checkProcessInvalid: boolean = false; 
    checkProcessInput: boolean = false; // check if process have two same status, action, post status, post process
    isShowRadius: boolean = false;
    actionItems: TSDB_ACTION_ENTITY[];
    statusItems: TSDB_STATUS_ENTITY[];
    postProcessItems: any = [{ id: '', processName: "---"}, { id: 'Chuyển bước', processName: "Chuyển bước"}, { id: 'Thay đổi thông tin', processName: "Thay đổi thông tin"}, { id: 'Kết thúc yêu cầu', processName: "Kết thúc yêu cầu"}, { id: 'Kết thúc loại yêu cầu', processName: "Kết thúc loại yêu cầu"}];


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
                this.getProcessStep();
                
                break;
        }
        this.initComboboxs();
        this.appToolbar.setUiAction(this);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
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

        if (this.editPageState != EditPageState.add) {
            let filterAction = new TSDB_PROCESS_STEP_ACTION_ENTITY();
            filterAction.maxResultCount = 10000;
            filterAction.skipCount = 0;
            filterAction.stepId = this.inputModel.id;

            try {
                let response = await this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Search(filterAction).pipe(timeout(5000)).toPromise();
                let items = response.items;
                if (items) {
                    this.actionAndStatus = items;
                    this.inputModel.actionAndStatus = items;
                    if (this.actionAndStatus.length > 0) {
                        for (let i = 0; i < this.actionAndStatus.length; i++) {
                            this.checkeds.push(false);
                            this.checkUpdate.push(false);
                        }
                    }
                }
                else this.actionAndStatus = [];
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }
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
        this.updateView();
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

        if (this.actionAndStatus && (this.actionAndStatus.length > 1) && !this.checkProcessInvalid) {
            this.checkProcessInput = this.checkProcess();
        }

        if ((this.editForm as any).form.invalid || !this.inputModel.initialStatusId || this.checkProcessInvalid || this.checkProcessInput) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        
        this.saving = true;
        this.inputModel.makerId = this.appSession.user.userName;
        if (this.actionAndStatus.length > 0) {
            for ( let i = 0; i < this.actionAndStatus.length; i++) {
                if (!this.actionAndStatus[i].postProcess) {
                    this.actionAndStatus[i].postProcess = '---';
                }
            }
        }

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
                },
                error => {
                    this.showErrorMessage(error.message);
                });

            this.isShowRadius = false;
            this.inputModel = new TSDB_PROCESS_STEP_ENTITY();
            this.inputModel.recordStatus = RecordStatusConsts.Active;
            this.actionAndStatus = [];
            this.isShowError = false;
            this.checkProcessInvalid = false;
            this.checkProcessInput = false;
            this.updateView();
        }
        else {
            let listUpdate = new Array<TSDB_PROCESS_STEP_ACTION_ENTITY>();
            let listIns = new Array<TSDB_PROCESS_STEP_ACTION_ENTITY>();

            for (let i = 0; i < this.checkUpdate.length; i++) {
                if (this.checkUpdate[i]) {
                    if (this.actionAndStatus[i].id) {
                        this.actionAndStatus[i].stepId = this.inputModel.id;
                        listUpdate.push(this.actionAndStatus[i]);
                    }
                    else {
                        this.actionAndStatus[i].stepId = this.inputModel.id;
                        listIns.push(this.actionAndStatus[i]);
                    }
                }
            }

            if (listUpdate.length > 0) {
                this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Upd(listUpdate).pipe(timeout(5000)).subscribe(response => {
                    if (!response['result']) {
                        this.showErrorMessage(response['errorDesc']);
                        return;
                    }
                },
                error => {
                    this.showErrorMessage(error.message);
                });
            }

            if (listIns.length > 0) {
                this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Ins(listIns).pipe(timeout(5000)).subscribe(response => {
                    if (!response['ids']) {
                        this.showErrorMessage(response['errorDesc']);
                        return;
                    }
                },
                error => {
                    this.showErrorMessage(error.message);
                });
            }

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
                    }
                },
                error => {
                    this.showErrorMessage(error.message);
                });

            this.updateView();
        }
    }

    goBack() {
        this.navigatePassParam('/app/admin/process-step', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_PROCESS_STEP_ENTITY): void {
    }
    onDelete(item: TSDB_PROCESS_STEP_ENTITY): void {
    }
    onApprove(item: TSDB_PROCESS_STEP_ENTITY): void {
        
    }

    onViewDetail(item: TSDB_PROCESS_STEP_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    addProcess(){
        let process = new TSDB_PROCESS_STEP_ACTION_ENTITY();
        this.checkeds.push(false);
        this.checkUpdate.push(false);
        this.actionAndStatus.push(TSDB_PROCESS_STEP_ACTION_ENTITY.fromJS(process));
        this.updateView();
    }

    updateProcess(){
    }

    deleteProcess(){
        if (this.allChecked) {
            if (this.editPageState != EditPageState.add) {
                let listDelete = new Array<number>();
                for (let i = 0; i < this.actionAndStatus.length; i++) {
                    if (this.actionAndStatus[i].id) {
                        listDelete.push(this.actionAndStatus[i].id);
                    }
                }

                if (listDelete.length > 0) {
                    this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
                        if (!response['result']) {
                            this.showErrorMessage(response['errorDesc']);
                            this.updateView();
                            return;
                        }
                        else console.log("response", response);
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
                }
            }

            this.actionAndStatus = [];
            this.checkeds = [];
            this.checkUpdate = [];
            this.allChecked = false;
            this.updateView();
            return;
        }

        if (this.editPageState != EditPageState.add) {
            let listDelete = new Array<number>();
            for (let i = 0; i < this.actionAndStatus.length; i++) {
                if (this.checkeds[i] && this.actionAndStatus[i].id) {
                    listDelete.push(this.actionAndStatus[i].id);
                }
            }

            if (listDelete.length > 0) {
                this.processStepActionService.TSDB_PROCESS_STEP_ACTION_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
                    if (!response['result']) {
                        this.showErrorMessage(response['errorDesc']);
                        this.updateView();
                        return;
                    }
                    else console.log("response", response);
                },
                error => {
                    this.showErrorMessage(error.message);
                });
            }
        }

        let checkedProcesses = this.actionAndStatus.filter((_, index) => !this.checkeds[index]);
        this.actionAndStatus = checkedProcesses;
        let checkUpdatePtocesses = this.checkUpdate.filter((_, index) => !this.checkeds[index]);
        this.checkUpdate = checkUpdatePtocesses;
        let filteredCheckeds = this.checkeds.filter(value => !value);
        this.checkeds = filteredCheckeds;
        this.updateView();
    }

    onAllCheckedChange(event) {
        if (event) {
            this.allChecked = event;
            this.checkeds = this.checkeds.map(() => true);
            this.updateView();
        }
    }

    trackByProcessId(index, process: TSDB_PROCESS_STEP_ACTION_ENTITY): string {
        return index;
    }

    onChangeInitialStatus(event){
        if (event) {
            this.inputModel.initialStatusId = event.id;
            this.inputModel.initialStatusName = event.statusName;
            this.updateView();
        }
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

    onChangeStatus(event, index){
        if (event.statusName) {
            this.actionAndStatus[index].statusId = event.id;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }

    onChangeAction(event, index){
        if (event) {
            this.actionAndStatus[index].actionId = event.id;
            this.actionAndStatus[index].actionName = event.actionName;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }

    onChangePostStatus(event, index){
        if (event) {
            this.actionAndStatus[index].postStatusId = event.id;
            this.actionAndStatus[index].postStatusName = event.statusName;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }

    onChangePostProcess(event, index){
        if (event) {
            console.log("event", event.processName);
            this.actionAndStatus[index].postProcess = event.processName;
            this.checkUpdate[index] = true;
            this.updateView();
        }
        else {
            this.actionAndStatus[index].postProcess = '';
            this.checkUpdate[index] = true;
        }
    }

    checkProcess() {
        let check: boolean = false;
        for (let i = 0; i < this.actionAndStatus.length - 1; i++) {
            if (check) break;
            else {
                for (let j = i + 1; j < this.actionAndStatus.length; j++) {
                    if (this.actionAndStatus[i].statusId == this.actionAndStatus[j].statusId && this.actionAndStatus[i].actionId == this.actionAndStatus[j].actionId && this.actionAndStatus[i].postStatusId == this.actionAndStatus[j].postStatusId && this.actionAndStatus[i].postProcess == this.actionAndStatus[j].postProcess) {
                        check = true;
                        break;
                    }
                    else check = false;
                    console.log("check",i,' and ', j, ' = ', check);
                }
            }
        }
        return check;
    }
}
