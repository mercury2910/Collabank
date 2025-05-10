import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as _ from 'lodash';
import { TSDB_RequestTypeServiceProxy, TSDB_REQTYPE_ENTITY, UltilityServiceProxy, TSDB_PROCESS_STEP_REQTYPE_ENTITY, TSDB_ProcessStepRequestTypeServiceProxy, TSDB_ProcessStepServiceProxy, TSDB_PROCESS_STEP_ENTITY } from '@shared/service-proxies/service-proxies';
import { EditPageState } from '@app/ultilities/enum/edit-page-state';
import { AllCodes } from '@app/ultilities/enum/all-codes';
import { finalize, timeout } from 'rxjs/operators';
import { IUiAction } from '@app/ultilities/ui-action';
import { AuthStatusConsts } from '@app/admin/core/ultils/consts/AuthStatusConsts';
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { ActivatedRoute } from '@angular/router';

@Component({
    templateUrl: './request-type-view.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class RequestTypeViewComponent extends ListComponentBase<TSDB_PROCESS_STEP_REQTYPE_ENTITY> implements OnInit, IUiAction<TSDB_PROCESS_STEP_REQTYPE_ENTITY>, AfterViewInit {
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
    filterInput: TSDB_PROCESS_STEP_REQTYPE_ENTITY = new TSDB_PROCESS_STEP_REQTYPE_ENTITY();
    isApproveFunct: boolean;

    get disableInput(): boolean {
        return this.editPageState == EditPageState.viewDetail;
    }

    resultTypeItems: any = [{ id: 'Thành công/ Không thành công', resultTypeName: "Thành công/ Không thành công"}, { id: 'Nhận kết quả/ Nhận phiếu hẹn', resultTypeName: "Nhận kết quả/ Nhận phiếu hẹn"}];


    ngOnInit(): void {
        this.appToolbar.setRole('RequestType', false, false, false, false, false, false, true, false);
        this.appToolbar.setEnableForViewDetailPage();
        this.getRequestType();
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

        this.updateView();
    }

    saveInput() {
        
    }

    goBack() {
        this.navigatePassParam('/app/admin/request-type', null, undefined);
    }

    onAdd(): void {
    }
    onUpdate(item: TSDB_PROCESS_STEP_REQTYPE_ENTITY): void {
    }
    onDelete(item: TSDB_PROCESS_STEP_REQTYPE_ENTITY): void {
    }
    onApprove(item: TSDB_PROCESS_STEP_REQTYPE_ENTITY): void {
        if (!this.inputModel.id) {
            return;
        }
        this.message.confirm(
            this.l('ApproveWarningMessage', this.l(this.inputModel.reqTypeName)),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this.saving = true;
                    this.requestTypeService.TSDB_REQTYPE_App(this.inputModel.id)
                        .pipe(timeout(5000), finalize(() => { this.saving = false; }))
                        .subscribe((response) => {
                            if (response['result'] != '0') {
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

    onViewDetail(item: TSDB_PROCESS_STEP_REQTYPE_ENTITY): void {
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
            this.filterInputSearch.reqTypeId = +this.inputModel.id;
        }

        this.processStepRequestTypeService.TSDB_PROCESS_STEP_REQTYPE_Search(this.filterInputSearch)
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
