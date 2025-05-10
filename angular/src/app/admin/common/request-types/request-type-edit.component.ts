import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_RequestTypeServiceProxy, TSDB_REQTYPE_ENTITY, UltilityServiceProxy, TSDB_PROCESS_STEP_REQTYPE_ENTITY, TSDB_ProcessStepRequestTypeServiceProxy, TSDB_ProcessStepServiceProxy, TSDB_PROCESS_STEP_ENTITY } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './request-type-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class RequestTypeEditComponent extends DefaultComponentBase implements OnInit, IUiAction<TSDB_REQTYPE_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private requestTypeService: TSDB_RequestTypeServiceProxy,
        private processStepService: TSDB_ProcessStepServiceProxy,
        private processStepRequestTypeService: TSDB_ProcessStepRequestTypeServiceProxy,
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

    inputModel: TSDB_REQTYPE_ENTITY = new TSDB_REQTYPE_ENTITY();
    filterInput: TSDB_REQTYPE_ENTITY;
    isApproveFunct: boolean;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    checkStepId: boolean = false;
    isShowError = false;
    checkProcessInvalid = false;
    stepItems: TSDB_PROCESS_STEP_ENTITY[];
    resultTypeItems: any = [{ id: 'Thành công/ Không thành công', resultTypeName: "Thành công/ Không thành công"}, { id: 'Nhận kết quả/ Nhận phiếu hẹn', resultTypeName: "Nhận kết quả/ Nhận phiếu hẹn"}];

    processSteps: TSDB_PROCESS_STEP_REQTYPE_ENTITY[] = [];
    allChecked: boolean = false;
    checkeds: boolean[] = [];
    checkUpdate: boolean[] = [];
    checkRequiredCommit: boolean[] = [];

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('RequestType', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('RequestType', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getRequestType();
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
        let filterAction = new TSDB_PROCESS_STEP_ENTITY();
        filterAction.maxResultCount = 10000;
        filterAction.skipCount = 0;
        filterAction.authStatus = "A";
        filterAction.recordStatus = "1";

        try {
            let response = await this.processStepService.TSDB_PROCESS_STEP_Search(filterAction).pipe(timeout(5000)).toPromise();
            if (response.items) {
                this.stepItems = response.items;
            } else this.stepItems = [];
        }
        catch (error) {
            this.showErrorMessage(error.message);
        }

        // this.processStepService.TSDB_PROCESS_STEP_Search(filterAction).pipe(timeout(5000)).subscribe(response => {
        //     if (response.items) {
        //         this.stepItems = response.items;
        //     } else this.stepItems = [];
        // },
        // error => {
        //     this.showErrorMessage(error.message);
        // });

        if (this.editPageState != EditPageState.add) {
            console.log("test-reqtype")
            let filterAction = new TSDB_PROCESS_STEP_REQTYPE_ENTITY();
            filterAction.maxResultCount = 10000;
            filterAction.skipCount = 0;
            filterAction.reqTypeId = +this.inputModel.id;

            try {
                let response = await this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Search(filterAction).pipe(timeout(5000)).toPromise();
                if (response.items) {
                    this.processSteps = response.items;
                    console.log("response",response.items);
                    this.inputModel.processSteps = response.items;
                    if (this.processSteps.length > 0) {
                        for (let i = 0; i < this.processSteps.length; i++) {
                            this.checkeds.push(false);
                            this.checkUpdate.push(false);
                            this.checkRequiredCommit.push(true);
                        }
                    } else this.processSteps = [];
                }
            }
            catch (error) {
                this.showErrorMessage(error.message);
            }

            // this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Search(filterAction).pipe(timeout(5000)).subscribe(response => {
            //     if (response.items) {
            //         this.processSteps = response.items;
            //         console.log("response",response.items);
            //         this.inputModel.processSteps = response.items;
            //         if (this.processSteps.length > 0) {
            //             for (let i = 0; i < this.processSteps.length; i++) {
            //                 this.checkeds.push(false);
            //                 this.checkUpdate.push(false);
            //                 this.checkRequiredCommit.push(true);
            //             }
            //         }
            //     }
            // },
            // error => {
            //     this.showErrorMessage(error.message);
            // });
        }
        console.log("this.prrocess",this.processSteps);
        this.updateView();
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getRequestType() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
            }
            else {
                this.requestTypeService.TSDB_REQTYPE_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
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

        if (this.processSteps.length > 0) {
            for (let i = 0; i < this.processSteps.length; i++) {
                if (!this.processSteps[i].stepId || (!this.checkRequiredCommit[i] && (this.processSteps[i].timeInProvince && this.processSteps[i].timeOutProvince)) || (this.checkRequiredCommit[i] && (!this.processSteps[i].timeInProvince || !this.processSteps[i].timeOutProvince))) {
                    this.checkProcessInvalid = true;
                    break;
                }
                else this.checkProcessInvalid = false;
            }
        }

        if ((this.editForm as any).form.invalid || !this.inputModel.resultType || this.checkProcessInvalid || this.checkStepId) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        if (this.editPageState != EditPageState.viewDetail) {
            this.saving = true;
            this.inputModel.makerId = this.appSession.user.userName;
            if (!this.inputModel.id) {
                this.inputModel.processSteps = this.processSteps;
                this.requestTypeService.TSDB_REQTYPE_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.inputModel.id = response['id'];
                            this.addNewSuccess();

                            if (!this.isApproveFunct) {
                                this.requestTypeService.TSDB_REQTYPE_App(response['id'])
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (response['result'] != '0') {
                                            this.showErrorMessage(response.errorDesc);
                                        }
                                    },
                                    error => {
                                        this.showErrorMessage(error.message);
                                    });
                            }
                        }
                        this.inputModel = new TSDB_REQTYPE_ENTITY();
                        this.inputModel.recordStatus = RecordStatusConsts.Active;
                        this.processSteps = [];
                        this.isShowError = false;
                        this.checkProcessInvalid = false;
                        this.allChecked = false;
                        this.checkeds = [];
                        this.checkUpdate = [];
                        this.checkRequiredCommit = [];
                        this.updateView();
                    },
                    error => {
                        this.showErrorMessage(error.message);
                    });
            }
            else {
                let listUpdate = new Array<TSDB_PROCESS_STEP_REQTYPE_ENTITY>();
                let listIns = new Array<TSDB_PROCESS_STEP_REQTYPE_ENTITY>();

                for (let i = 0; i < this.checkUpdate.length; i++) {
                    if (this.checkUpdate[i]) {
                        if (this.processSteps[i].id) {
                            this.processSteps[i].reqTypeId = +this.inputModel.id;
                            listUpdate.push(this.processSteps[i]);
                        }
                        else {
                            this.processSteps[i].reqTypeId = +this.inputModel.id;
                            listIns.push(this.processSteps[i]);
                        }
                    }
                }

                if (listUpdate.length > 0) {
                    this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Upd(listUpdate).pipe(timeout(5000)).subscribe(response => {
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

                if (listIns.length > 0) {
                    this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Ins(listIns).pipe(timeout(5000)).subscribe(response => {
                        if (!response['ids']) {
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

                this.requestTypeService.TSDB_REQTYPE_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                    .subscribe((response) => {
                        if (!response['id']) {
                            this.showErrorMessage(response['errorDesc']);
                        }
                        else {
                            this.updateSuccess();
                            if (!this.isApproveFunct) {
                                this.requestTypeService.TSDB_REQTYPE_App(this.inputModel.id)
                                    .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                    .subscribe((response) => {
                                        if (response['result'] != '0') {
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
        this.navigatePassParam('/app/admin/request-type', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_REQTYPE_ENTITY): void {
    }
    onDelete(item: TSDB_REQTYPE_ENTITY): void {
    }
    onApprove(item: TSDB_REQTYPE_ENTITY): void {
        
    }

    onViewDetail(item: TSDB_REQTYPE_ENTITY): void {
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    addProcess(){
        let process = new TSDB_PROCESS_STEP_REQTYPE_ENTITY();
        this.checkeds.push(false);
        this.checkUpdate.push(false);
        this.checkRequiredCommit.push(false);
        this.processSteps.push(TSDB_PROCESS_STEP_REQTYPE_ENTITY.fromJS(process));
        this.updateView();
    }

    updateProcess(){
    }

    deleteProcess(){
        if (this.allChecked) {
            if (this.editPageState != EditPageState.add) {
                let listDelete = new Array<number>();
                for (let i = 0; i < this.processSteps.length; i++) {
                    if (this.processSteps[i].id) {
                        listDelete.push(this.processSteps[i].id);
                    }
                }

                if (listDelete.length > 0) {
                    this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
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

            this.processSteps = [];
            this.checkeds = [];
            this.checkUpdate = [];
            this.checkRequiredCommit = [];
            this.allChecked = false;
            this.updateView();
            return;
        }

        if (this.editPageState != EditPageState.add) {
            let listDelete = new Array<number>();
            for (let i = 0; i < this.processSteps.length; i++) {
                if (this.checkeds[i] && this.processSteps[i].id) {
                    listDelete.push(this.processSteps[i].id);
                }
            }

            if (listDelete.length > 0) {
                this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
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

        let checkedProcesses = [];
        let checkUpdatePtocesses = [];
        let checkRequiredCommit = [];
        let filteredCheckeds = [];

        for (let i = 0; i < this.checkeds.length; i++) {
            if (!this.checkeds[i]) {
                checkedProcesses.push(this.processSteps[i]);
                checkUpdatePtocesses.push(this.checkUpdate[i]);
                checkRequiredCommit.push(this.checkRequiredCommit[i]);
                filteredCheckeds.push(this.checkeds[i]);
            }
        }
        this.processSteps = checkedProcesses;
        this.checkUpdate = checkUpdatePtocesses;
        this.checkRequiredCommit = checkRequiredCommit;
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

    trackByProcessId(index, process: TSDB_PROCESS_STEP_REQTYPE_ENTITY): string {
        return index;
    }

    onChangeStep(event, index){
        if (event) {
            for (let i = 0; i < this.processSteps.length; i++){
                if (i != index && this.processSteps[i].stepId == event.id) {
                    this.checkStepId = true;
                    this.updateView();
                    return;
                } else this.checkStepId = false;
            }

            this.processSteps[index].stepId = +event.id;
            this.checkUpdate[index] = true;

            if (event.requiredCommit) {
                this.checkRequiredCommit[index] = true;
            }
            else this.checkRequiredCommit[index] = false;

            this.updateView();
        }
    }

    onChangeTimeInProvince(event, index){
        if (event) {
            this.processSteps[index].timeInProvince = +(event.target as HTMLInputElement).value;
            this.checkUpdate[index] = true;        
            this.updateView();
        }
    }

    onChangeTimeOutProvince(event, index){
        if (event) {
            this.processSteps[index].timeOutProvince = +(event.target as HTMLInputElement).value;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }
}
