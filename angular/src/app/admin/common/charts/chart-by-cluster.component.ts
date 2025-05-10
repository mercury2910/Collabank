import { AfterViewChecked, AfterViewInit, ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild, ViewEncapsulation, Injector } from '@angular/core';
import { ChartOptions, ChartType } from 'chart.js';
import { BaseChartDirective, Label, monkeyPatchChartJsLegend, monkeyPatchChartJsTooltip } from 'ng2-charts';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { TSDB_REQTYPE_ENTITY, TSDB_RequestTypeServiceProxy, TSDB_ChartByClusterServiceProxy } from '@shared/service-proxies/service-proxies';
import { finalize, timeout } from 'rxjs/operators';
import * as moment from 'moment';
import { Select2CustomComponent } from '@app/admin/core/controls/custom-select2/select2-custom.component';
@Component({
    templateUrl: './chart-by-cluster.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ChartByClusterComponent extends DefaultComponentBase implements OnInit {
    constructor(
        injector: Injector,
				private _tsdbRequestTypeService: TSDB_RequestTypeServiceProxy,
        private _tsdbChartByClusterService: TSDB_ChartByClusterServiceProxy,
        //private cdr: ChangeDetectorRef, 
        //private ref : ElementRef
        ) {
        super(injector);
      }

	ngAfterViewChecked(): void {
	}

	ngAfterViewInit(): void {
	}

	reqTypeId: string = "";
	receivingTimeMin: moment.Moment = null;
	receivingTimeMax: moment.Moment = null;
	colorArray: string[] = [
		'rgb(255, 99, 132, 0.5)',
		'rgb(255, 159, 64, 0.5)',
		'rgb(255, 205, 86, 0.5)',
		'rgb(75, 192, 192, 0.5)',
		'rgb(54, 162, 235, 0.5)',
		'rgb(153, 102, 255, 0.5)',
		'rgb(201, 203, 207, 0.5)'
	];

	ngOnInit(): void {
		this.initComboboxs();
	}

	ngOnDestroy(): void {
	}

	reqTypeItems: TSDB_REQTYPE_ENTITY[];
	async initComboboxs() {
		let filterReqtype = new TSDB_REQTYPE_ENTITY();
		filterReqtype.maxResultCount = 1000;
		filterReqtype.skipCount = 0;
		filterReqtype.authStatus = 'A';
		filterReqtype.recordStatus = "1";

		try {
			let response = (await this._tsdbRequestTypeService.TSDB_REQTYPE_Search(filterReqtype).pipe(timeout(5000)).toPromise()).items;
			if (response) this.reqTypeItems = response;
			else this.reqTypeItems = [];
		}
		catch (error) {
			this.showErrorMessage(error.message);
		}

		this.updateView();
	}

	@ViewChild(BaseChartDirective) chart: BaseChartDirective;
	sum = 0;
	// Pie
	public barChartOptions: ChartOptions = {
		responsive: true,
		tooltips: {
			enabled: true,
			mode: 'single',
			callbacks: {
			  label: (tooltipItem, data) => {
				var label = data.labels[tooltipItem.index];
				var datasetLabel = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
				return label + ': ' + datasetLabel.toString().replace(/(\d)(?=(\d{3})+(?!\d))/g, '$1,');
			  }
			}
		},
		plugins: {
			datalabels: {
				formatter: (value, ctx) => {
					let sum = 0;
					let dataArr : any[] = ctx.chart.data.datasets[0].data;
					
					dataArr.map(data => {
						sum += data;
					});

					if(value != 0){
						return value
					}
					if(this.barChartData.length <=2){
						let percentage = (value*100 / sum).toFixed(1)+"%";
						return percentage;
					}

					return ctx.chart.data.datasets[0].data[ctx.dataIndex] + '%';
				},
				
				color: '#000',
                align: 'end',
                anchor: 'end',
			},
		},
		legend: {position: 'top'},
		title: {fontColor: '#000', position: 'top'},
        scales: {
            xAxes: [{
                ticks: {
                    beginAtZero: true
                }
            }],
            yAxes: [{
                ticks: {
                    beginAtZero: true
                }
            }]
        }
	};
	public barChartLabels: Label[] = [];
	public barChartData: any[] = [];
	public barChartType: ChartType = 'bar';
	public barChartLegend = false;
	public barChartPlugins = [];
	public chartColors: Array<any> = [];

	parseData(response) {
		console.log("response chart", response);
		let values = Object.values(response);

		let allData : any = values.reduce(function (flat : any[], toFlatten) {
			return flat.concat(toFlatten);
			}, []);

		console.log("allData", allData);
		console.log("value", values);
		let n = allData.length;

		this.barChartLabels = [];
		this.barChartData = [];
		// this.chartColors= [];
		
		let colors = [];

		for(let i=0;i<n;i++){
			let v : any[] = Object.values(allData[i]);
			this.barChartLabels.push(v[0]);
			let c = this.colorArray[0];
			colors.push(c);

			this.barChartData.push(v[1].toFixed(2));
		}
		this.chartColors.push({ 
				backgroundColor: colors,
				borderColor: colors,
				pointBackgroundColor: colors,
				pointBorderColor: '#fff',
				pointHoverBackgroundColor: '#fff',
				pointHoverBorderColor: colors
			}
		)

		this.chart.update();
		this.updateView();
	}

	search() {
		this._tsdbChartByClusterService.TSDB_CHART_BY_CLUSTER_Search(this.reqTypeId, this.receivingTimeMin ? this.receivingTimeMin.format('YYYY-MM-DD') : "", this.receivingTimeMax ? this.receivingTimeMax.format('YYYY-MM-DD') : "").pipe(timeout(5000)).subscribe(response => {
			if (response) {
				console.log("test chart", response);
				this.parseData(response);
			}
		},
		error => {
				this.showErrorMessage(error.message);
		});

		this.updateView();
	}
}
