import { Component, Injector, ViewChild, Output, EventEmitter, OnInit, ViewEncapsulation, ElementRef, AfterViewInit,Input } from '@angular/core';
import { ComponentBase } from "@app/ultilities/component-base";
import { PopupFrameComponent } from "../popup-frames/popup-frame.component";
import { ListComponentBase } from "@app/ultilities/list-component-base";
import { TSDB_ACTION_ENTITY, TSDB_ActionServiceProxy, TSDB_REASON_ENTITY, TSDB_ReasonServiceProxy, TSDB_ACTION_MODAL_ENTITY } from "@shared/service-proxies/service-proxies";
import { finalize } from "rxjs/operators";
import { AuthStatusConsts } from "../../ultils/consts/AuthStatusConsts";
import { RecordStatusConsts } from "../../ultils/consts/RecordStatusConsts";
import { PopupBaseComponent } from "../../ultils/popup-base.component";
import { DefaultComponentBase } from '@app/ultilities/default-component-base';
import { IUiAction } from '@app/ultilities/ui-action';
import { AppComponentBase } from '@shared/common/app-component-base';
import { AppUiCustomizationService } from '@shared/common/ui/app-ui-customization.service';
import * as _ from 'lodash';
import { ChangeDetectionComponent } from '../../ultils/change-detection.component';

@Component({
    selector: "action-modal",
    templateUrl: "./action-modal.component.html",
    encapsulation: ViewEncapsulation.None
})
export class ActionModalComponent extends ChangeDetectionComponent implements OnInit {
    constructor(
        injector: Injector,
        private actionService: TSDB_ActionServiceProxy,
        private reasonService: TSDB_ReasonServiceProxy
    ) {
        super(injector);
        this.result = new TSDB_ACTION_MODAL_ENTITY();
    }

    @ViewChild('popupFrame') modal: PopupFrameComponent;
    @Output() onSelect: EventEmitter<any> = new EventEmitter<any>();
    @Input() ActionTitle: string = 'Popup Hành động'
    @Input() processId: string;

    result: TSDB_ACTION_MODAL_ENTITY;
    lstUnit: TSDB_ACTION_ENTITY[];
    lstReason: TSDB_REASON_ENTITY[];
    showReason: boolean = false;
    isShowError: boolean = false;

    ngOnInit(): void {
        if (!this.processId) this.processId = '';
        this.initComboFromApi();
    }

    async initComboFromApi(){
        // let filter = new TSDB_ACTION_ENTITY();
        // filter.recordStatus = RecordStatusConsts.Active;
        // filter.authStatus = AuthStatusConsts.Approve;
        // filter.maxResultCount = 500;

        try {
            let response = await this.actionService.TSDB_ACTION_ByProcessId(this.processId).toPromise();
            if (response) {
                console.log("respone-action",response);
                this.lstUnit = response;
            }
        }
        catch (error) {
            console.error(error);
        }

        let filterReason = new TSDB_REASON_ENTITY();
        filterReason.recordStatus = RecordStatusConsts.Active;
        filterReason.authStatus = AuthStatusConsts.Approve;
        filterReason.maxResultCount = 500;

        try {
            let response = await this.reasonService.TSDB_REASON_Search(filterReason).toPromise();
            if (response) {
                this.lstReason = response.items;
                // this.updateView();
            }
        }
        catch (error) {
            console.error(error);
        }
        
        console.log("init combo");
        this.updateView();
    }
    
    accept() {
        this.onSelect.emit(this.result);
        this.result = new TSDB_ACTION_MODAL_ENTITY();
        this.updateParentView();
        this.close();
    }

    async buttonSearch() {
        this.initComboFromApi();
    }

    show(): void {
        this.modal.show();
    }

    onShown(){
        
    }

    close(){
        this.modal.close();
    }

    onChangeAction(event){
        if (event) {
            console.log("event action", event);
            this.result.actionId = event.id;
            this.result.actionName = event.actionName;
            if (event.requiredReason){
                this.showReason = true;
            }
            else {
                this.showReason = false;
            }

            console.log("change action");
            this.updateView();
        }
    }

    onChangeReason(event){
        if (event) {
            console.log("event reason", event);
            this.result.reasonId = event.id;
            this.result.reasonName = event.reasonName;

            console.log("change reason");
            this.updateView();
        }
    }
}
