import { AfterViewChecked, AfterViewInit, ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild, ViewEncapsulation, Injector } from '@angular/core';
import { ChartOptions, ChartType } from 'chart.js';
import { BaseChartDirective, Label, monkeyPatchChartJsLegend, monkeyPatchChartJsTooltip } from 'ng2-charts';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { TSDB_ClusterServiceProxy, TSDB_CLUSTER_ENTITY, TSDB_ChartByRequestTypeServiceProxy, RESULT_CHART_BY_REQTYPE} from '@shared/service-proxies/service-proxies';
import { finalize, timeout } from 'rxjs/operators';
import * as moment from 'moment';
import { opacity } from 'html2canvas/dist/types/css/property-descriptors/opacity';
@Component({
    templateUrl: './chart-by-request-type.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class ChartByRequestTypeComponent extends DefaultComponentBase implements OnInit {
    constructor(
        injector: Injector,
				private _tsdbClusterService: TSDB_ClusterServiceProxy,
				private _tsdbChartByRequestTypeService: TSDB_ChartByRequestTypeServiceProxy,
        //private cdr: ChangeDetectorRef, 
        //private ref : ElementRef
        ) {
        super(injector);
      }

	ngAfterViewChecked(): void {
	}

	ngAfterViewInit(): void {
	}

	clusterId: string = "";
	receivingTimeMin: moment.Moment = null;
	receivingTimeMax: moment.Moment = null;
	ngOnInit(): void {
		this.initComboboxs();
	}

	ngOnDestroy(): void {
	}

	clusterItems: TSDB_CLUSTER_ENTITY[];
	async initComboboxs() {
		let filterCluster = new TSDB_CLUSTER_ENTITY();
		filterCluster.maxResultCount = 1000;
		filterCluster.skipCount = 0;
		filterCluster.authStatus = 'A';
		filterCluster.recordStatus = "1";

		try {
			let response = (await this._tsdbClusterService.TSDB_CLUSTER_Search(filterCluster).pipe(timeout(5000)).toPromise()).items;
			if (response) this.clusterItems = response;
			else this.clusterItems = [];
			console.log("clusterItems", this.clusterItems);
		}
		catch (error) {
			this.showErrorMessage(error.message);
		}

		// this._tsdbClusterService.TSDB_CLUSTER_Search(filterCluster).pipe(timeout(5000)).subscribe(response => {
		// 	if (response.items) {
		// 			this.clusterItems = response.items;
		// 	} else this.clusterItems = [];
		// },
		// error => {
		// 		this.showErrorMessage(error.message);
		// });

		this.updateView();
	}

	@ViewChild(BaseChartDirective) chart: BaseChartDirective;
	sum = 0;
	colorArray: string[] = [
		'rgb(255, 99, 132, 0.5)',
		'rgb(255, 159, 64, 0.5)',
		'rgb(255, 205, 86, 0.5)',
		'rgb(75, 192, 192, 0.5)',
		'rgb(54, 162, 235, 0.5)',
		'rgb(153, 102, 255, 0.5)',
		'rgb(201, 203, 207, 0.5)'
	];
	// Pie
	public pieChartOptions: ChartOptions = {
		responsive: true,
		tooltips: {
			enabled: true,
			mode: 'single',
			callbacks: {
			  label: (tooltipItem, data) => {
				var label = data.labels[tooltipItem.index];
				var datasetLabel = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
				return label + ': ' + datasetLabel.toString().replace(/(\d)(?=(\d{3})+(?!\d))/g, '$1,') + '%';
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
					if(this.pieChartData.length <=2){
						let percentage = (value*100 / sum).toFixed(1)+"%";
						return percentage;
					}

					return ctx.chart.data.datasets[0].data[ctx.dataIndex] + '%';
				},
				
				color: '#000',
			},
		},
		legend: {position: 'right', align: 'center'},
		title: {fontColor: '#fff'}
	};
	public pieChartLabels: Label[] = [];
	public pieChartData = [];
	public pieChartType: ChartType = 'doughnut';
	public pieChartLegend = {display: true};
	public pieChartPlugins = [];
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

		this.pieChartLabels = [];
		this.pieChartData = [];
		this.chartColors= [];
		
		let colors = [];

		if (n > 7) {
			allData.sort((a, b) => {
				let v1 : any[] = Object.values(a);
				let v2 : any[] = Object.values(b);
				return v2[1] - v1[1];
			});
			colors = this.colorArray;
			for(let i = 0;i < n;i++){
				let v : any[] = Object.values(allData[i]);
				if (i > 7) {
					this.pieChartLabels[7] = "Others";
					this.pieChartData[7] = (parseFloat(this.pieChartData[7]) + v[1]).toFixed(2);
				}
				else {
					this.pieChartLabels.push(v[0]);
					this.pieChartData.push(v[1].toFixed(2));
				}
			}
		} 
		else {
			for(let i=0;i<n;i++){
				let v : any[] = Object.values(allData[i]);
				this.pieChartLabels.push(v[0]);
				let c = this.colorArray[i % this.colorArray.length];
				colors.push(c);
	
				this.pieChartData.push(v[1].toFixed(2));
			}
		}

		this.chartColors.push({ 
				backgroundColor: colors,
				opacity: 0.5,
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
		this._tsdbChartByRequestTypeService.TSDB_CHART_BY_REQTYPE_Search(this.clusterId, this.receivingTimeMin ? this.receivingTimeMin.format('YYYY-MM-DD') : "", this.receivingTimeMax ? this.receivingTimeMax.format('YYYY-MM-DD') : "").pipe(timeout(5000)).subscribe(response => {
			if (response) {
				console.log("test chart", response);
				this.parseData(response);
			}
		},
		error => {
				this.showErrorMessage(error.message);
		});
	}
}
