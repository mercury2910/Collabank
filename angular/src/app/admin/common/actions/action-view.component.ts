import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_ActionServiceProxy, TSDB_ACTION_ENTITY, UltilityServiceProxy, TSDB_ACTION_ROLE_ENTITY, TSDB_ActionRoleServiceProxy, RoleListDto, RoleServiceProxy } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, filter, timeout } from 'rxjs/operators';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './action-view.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ActionViewComponent extends ListComponentBase<TSDB_ACTION_ROLE_ENTITY> implements OnInit, IUiAction<TSDB_ACTION_ROLE_ENTITY>, AfterViewInit {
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
    }

    @ViewChild('editForm') editForm: ElementRef;
    @ViewChild('resultName') resultName: Select2CustomComponent;
    @ViewChild('roleName') roleName: ElementRef;

    EditPageState = EditPageState;
    AllCodes = AllCodes;
    editPageState: EditPageState;

    inputModel: TSDB_ACTION_ENTITY = new TSDB_ACTION_ENTITY();
    filterInput: TSDB_ACTION_ROLE_ENTITY = new TSDB_ACTION_ROLE_ENTITY();
    isApproveFunct: boolean;

    get disableInput(): boolean {
        return this.editPageState == EditPageState.viewDetail;
    }

    resultItems: any = [{ id: '', resultName: this.l('SelectAll')}, { id: 'Thành công/ Không thành công', resultName: "Thành công/ Không thành công"}, { id: 'Nhận kết quả/ Nhận phiếu hẹn', resultName: "Nhận kết quả/ Nhận phiếu hẹn"}];

    ngOnInit(): void {
        this.appToolbar.setRole('Action', false, false, false, false, false, false, true, false);
        this.appToolbar.setEnableForViewDetailPage();
        this.getAction();
        this.initComboboxs();
        this.appToolbar.setUiAction(this);

        setTimeout(()=>{this.filterInputSearch=this.filterInputSearch,this.search()}, 1000);
    }

    ngAfterViewInit(): void {
        // COMMENT: this.stopAutoUpdateView();
        this.setupValidationMessage();
    }

    initComboboxs() {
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
        
    }

    goBack() {
        this.navigatePassParam('/app/admin/action', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_ACTION_ROLE_ENTITY): void {
    }
    onDelete(item: TSDB_ACTION_ROLE_ENTITY): void {
    }
    onApprove(item: TSDB_ACTION_ROLE_ENTITY): void {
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
                            if (response['result'] != '0') {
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

    onViewDetail(item: TSDB_ACTION_ROLE_ENTITY): void {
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
            this.filterInputSearch.actionId = this.inputModel.id;
        }

        this.actionRoleService.TSDB_ACTION_ROLE_Search(this.filterInputSearch)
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
}
