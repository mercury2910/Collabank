import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ActionServiceProxy, TSDB_ACTION_ENTITY, UltilityServiceProxy, TSDB_ACTION_ROLE_ENTITY, TSDB_ActionRoleServiceProxy, RoleListDto, RoleServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, filter, timeout } from 'rxjs/operators';
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { RecordStatusConsts } from '@app/admin/core/ultils/consts/RecordStatusConsts';
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { CoreTableComponent } from '@app/admin/core/controls/core-table/core-table.component';
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './action-edit.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ActionEditComponent extends ListComponentBase<TSDB_ACTION_ENTITY> implements OnInit, IUiAction<TSDB_ACTION_ENTITY>, AfterViewInit {
    constructor(
        injector: Injector,
        private ultilityService: UltilityServiceProxy,
        private actionService: TSDB_ActionServiceProxy,
        private actionRoleService: TSDB_ActionRoleServiceProxy,
        private roleService: RoleServiceProxy,
        private route: ActivatedRoute,
    ) {
        super(injector);
        this.editPageState = this.getRouteData('editPageState');
        this.inputModel.id = this.getRouteParam('id');
        this.initFilter();
        this.initIsApproveFunct();
        // this.initComboboxs();
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('resultName') resultName: Select2CustomComponent;
    @ViewChild('roleName') roleName: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_ACTION_ENTITY = new TSDB_ACTION_ENTITY();
    filterInput: TSDB_ACTION_ENTITY;
    isApproveFunct: boolean;

    get disableInput(): boolean {
        if (this.editPageState == EditPageState.edit && this.inputModel.authStatus == AuthStatusConsts.Approve) {
            this.appToolbar.setButtonSaveEnable(false);
            return true;
        }
        return this.editPageState == EditPageState.viewDetail;
    }

    checkRoleId: boolean = false;
    isShowError = false;
    checkProcessInvalid: boolean = false;
    permissions: TSDB_ACTION_ROLE_ENTITY[] = [];
    allChecked: boolean = false;
    checkeds: boolean[] = [];
    checkUpdate: boolean[] = [];
    roleItems: RoleListDto[] = [];
    filterActionRoleInputSearch: TSDB_ACTION_ROLE_ENTITY = new TSDB_ACTION_ROLE_ENTITY();
    dataTableActionRole: CoreTableComponent<TSDB_ACTION_ROLE_ENTITY>;

    resultItems: any = [{ id: 'Thành công/ Không thành công', resultName: "Thành công/ Không thành công"}, { id: 'Nhận kết quả/ Nhận phiếu hẹn', resultName: "Nhận kết quả/ Nhận phiếu hẹn"}];

    ngOnInit(): void {
        switch (this.editPageState) {
            case EditPageState.add:
                this.inputModel.recordStatus = RecordStatusConsts.Active;
                this.appToolbar.setRole('Action', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                break;
            case EditPageState.edit:
                this.appToolbar.setRole('Action', false, false, true, false, false, false, false, false);
                this.appToolbar.setEnableForEditPage();
                this.getAction();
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
        let permission = '';
        let roleName = '';

        this.roleService.getRoles(permission, roleName).pipe(timeout(5000)).subscribe(response => {
            let items = response.items;
            this.roleItems = items;
            this.updateView();
        },
        error => {
            this.showErrorMessage(error.message);
        });

        if (this.editPageState != EditPageState.add) {
            let filterAction = new TSDB_ACTION_ROLE_ENTITY();
            filterAction.maxResultCount = 10000;
            filterAction.skipCount = 0;
            filterAction.actionId = this.inputModel.id;

            this.actionRoleService.TSDB_ACTION_ROLE_Search(filterAction).pipe(timeout(5000)).subscribe(response => {
                let items = response.items;
                if (items) {
                    this.permissions = items;
                    this.inputModel.permissions = items;
                    if (this.permissions.length > 0) {
                        for (let i = 0; i < this.permissions.length; i++) {
                            if (this.permissions[i].roleName == null) {
                                this.permissions[i].roleName = '';
                            }
                            this.checkeds.push(false);
                            this.checkUpdate.push(false);
                        }
                    }
                }
                this.updateView();
            },
            error => {
                this.showErrorMessage(error.message);
            });
        }
    }

    initIsApproveFunct() {
        this.ultilityService.isApproveFunct(this.getCurrentFunctionId()).subscribe(isApproveFunct => {
            this.isApproveFunct = isApproveFunct;
        })
    }

    getAction() {
        this.route.queryParams.subscribe(params => {
            if (params['item']) {
                this.inputModel = JSON.parse(params['item']);
                if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                    this.appToolbar.setButtonApproveEnable(false);
                }
                this.updateView();
            }
            else {
                this.actionService.TSDB_ACTION_ById(this.inputModel.id).pipe(timeout(5000)).subscribe(response => {
                    this.inputModel = response;
                    if (this.inputModel.authStatus == AuthStatusConsts.Approve) {
                        this.appToolbar.setButtonApproveEnable(false);
                    }
                    this.updateView();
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

        if (this.permissions.length > 0) {
            for (let i = 0; i < this.permissions.length; i++) {
                if (!this.permissions[i].roleId) {
                    this.checkProcessInvalid = true;
                    break;
                }
                else this.checkProcessInvalid = false;

                if (this.permissions.some((item, i) => this.permissions.indexOf(item) !== i && item.roleId == this.permissions[i].roleId)) {
                    this.checkRoleId = true;
                    break;
                } 
                else this.checkRoleId = false;
            }
        }
        else {
            this.checkProcessInvalid = false;
            this.checkRoleId = false;
        }

        if ((this.editForm as any).form.invalid || !this.inputModel.result || this.checkProcessInvalid || this.checkRoleId) {
            this.isShowError = true;
            this.showErrorMessage(this.l('FormInvalid'));
            this.updateView();
            return;
        }

        this.saving = true;
        this.inputModel.makerId = this.appSession.user.userName;
        if (!this.inputModel.id) {
            this.inputModel.permissions = this.permissions;
            this.actionService.TSDB_ACTION_Ins(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                .subscribe((response) => {
                    if (!response['id']) {
                        this.showErrorMessage(response['errorDesc']);
                    }
                    else {
                        this.inputModel.id = response['id'];
                        // this.getAction();
                        this.addNewSuccess();
                        if (!this.isApproveFunct) {
                            this.actionService.TSDB_ACTION_App(response['id'])
                                .pipe(finalize(() => { this.saving = false; }))
                                .subscribe((response) => {
                                    if (response.result != '0') {
                                        this.showErrorMessage(response.errorDesc);
                                    }
                                });
                            this.updateView();
                        }
                    }
                    this.inputModel = new TSDB_ACTION_ENTITY();
                    this.inputModel.recordStatus = RecordStatusConsts.Active;
                    this.permissions = [];
                    this.isShowError = false;
                    this.checkProcessInvalid = false;
                    this.checkeds = [];
                    this.checkUpdate = [];
                    this.allChecked = false;
                    this.checkRoleId = false;
                    this.checkProcessInvalid = false;
                    this.isShowError = false;
                    this.updateView();
                },
                error => {
                    this.showErrorMessage(error.message);
                });
        }
        else {
            let listUpdate = new Array<TSDB_ACTION_ROLE_ENTITY>();
            let listIns = new Array<TSDB_ACTION_ROLE_ENTITY>();

            for (let i = 0; i < this.checkUpdate.length; i++) {
                if (this.checkUpdate[i]) {
                    if (this.permissions[i].id) {
                        this.permissions[i].actionId = this.inputModel.id;
                        listUpdate.push(this.permissions[i]);
                    }
                    else {
                        this.permissions[i].actionId = this.inputModel.id;
                        listIns.push(this.permissions[i]);
                    }
                }
            }

            if (listUpdate.length > 0) {
                this.actionRoleService.TSDB_ACTION_ROLE_Upd(listUpdate).pipe(timeout(5000)).subscribe(response => {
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
                this.actionRoleService.TSDB_ACTION_ROLE_Ins(listIns).pipe(timeout(5000)).subscribe(response => {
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

            this.actionService.TSDB_ACTION_Upd(this.inputModel).pipe(timeout(5000), finalize(() => { this.saving = false; }))
                .subscribe((response) => {
                    if (!response['id']) {
                        this.showErrorMessage(response['errorDesc']);
                    }
                    else {
                        this.updateSuccess();
                        if (!this.isApproveFunct) {
                            this.actionService.TSDB_ACTION_App(this.inputModel.id)
                                .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                                .subscribe((response) => {
                                    if (response.result != '0') {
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
    }

    goBack() {
        this.navigatePassParam('/app/admin/action', null, undefined);
    }

    onAdd(): void {
    }
    onDelete(item: TSDB_ACTION_ENTITY): void {
    }
    onApprove(item: TSDB_ACTION_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.actionName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.actionService.TSDB_ACTION_App(this.inputModel.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (response.result != '0') {
                                this.showErrorMessage(response.errorDesc);
                            }
                            else {
                                this.approveSuccess();
                            }
                        },
                        error => {
                            this.showErrorMessage(error.message);
                        });
                }
            }
        );
    }

    onSave(): void {
        this.saveInput();
    }

    onSearch(): void {
    }

    onResetSearch(): void {
    }

    addProcess(){
        let process = new TSDB_ACTION_ROLE_ENTITY();
        this.checkeds.push(false);
        this.checkUpdate.push(false);
        this.permissions.push(TSDB_ACTION_ROLE_ENTITY.fromJS(process));
        this.updateView();
    }

    updateProcess(){
        this.updateView();
    }

    deleteProcess(){
        if (this.allChecked) {
            if (this.editPageState != EditPageState.add) {
                let listDelete = new Array<number>();
                for (let i = 0; i < this.permissions.length; i++) {
                    if (this.permissions[i].id) {
                        listDelete.push(this.permissions[i].id);
                    }
                }

                if (listDelete.length > 0) {
                    this.actionRoleService.TSDB_ACTION_ROLE_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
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

            this.permissions = [];
            this.checkeds = [];
            this.checkUpdate = [];
            this.allChecked = false;
            this.updateView();
            return;
        }

        if (this.editPageState != EditPageState.add) {
            let listDelete = new Array<number>();
            for (let i = 0; i < this.permissions.length; i++) {
                if (this.checkeds[i] && this.permissions[i].id) {
                    listDelete.push(this.permissions[i].id);
                }
            }

            if (listDelete.length > 0) {
                this.actionRoleService.TSDB_ACTION_ROLE_Del(listDelete).pipe(timeout(5000)).subscribe(response => {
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

        let checkedProcesses = this.permissions.filter((_, index) => !this.checkeds[index]);
        this.permissions = checkedProcesses;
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

    trackByProcessId(index, process: TSDB_ACTION_ROLE_ENTITY): string {
        return index;
    }

    onChangeRole(event, index){
        console.log("event", event);
        if (event) {
            for (let i = 0; i < this.permissions.length; i++){
                if (i != index && this.permissions[i].roleId == event.id + '') {
                    this.checkRoleId = true;
                    this.updateView();
                    return;
                }
            }
            this.permissions[index].roleId = event.id + '';
            this.permissions[index].description = event.displayName;
            this.checkUpdate[index] = true;
            this.updateView();
        }
    }
}
