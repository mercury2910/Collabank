import { Injector, Component, Input, OnInit, ViewChild } from '@angular/core';
import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { TSDB_ChartByRequestTypeServiceProxy } from '@shared/service-proxies/service-proxies';
import { ChartType, ChartOptions } from 'chart.js';
import * as moment from 'moment';
import { SingleDataSet, Label, BaseChartDirective } from 'ng2-charts';
import { timeout } from 'rxjs/operators';
// Pie Chart
@Component({
  selector: 'classification-by-nature',
  templateUrl: './classification-by-nature.component.html',
})
export class ClassificationByNatureComponent extends DefaultComponentBase implements OnInit {
  constructor(
    injector: Injector,
    private _tsdbChartByRequestTypeService: TSDB_ChartByRequestTypeServiceProxy,
  ) {
    super(injector);
  }
  pieChartOptions: ChartOptions = {
    responsive: true,
    legend: {
      position: 'right',
      align: 'start',
      display: true,
    },
    plugins: {
      datalabels: {
        formatter: (value, ctx) => {
          return value + '%';
        },
        color: '#000',
      },
    },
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
  };
  @Input() pieChartLabels: String[] = [];
  @Input() pieChartData: any[] = [];
  chartColors: any[] = [];
  pieChartType: ChartType = 'doughnut';
  pieChartLegend = { show: false };
  pieChartPlugins = [];
  clusterId: string = "";
  receivingTimeMin: moment.Moment = null;
  receivingTimeMax: moment.Moment = null;

  ngOnInit(): void {
    this.receivingTimeMin = moment().startOf('month');
    this.receivingTimeMax = moment().endOf('month');

    this.pieChartLabels = [];
    this.pieChartData = [];
    this.chartColors = [
      {
        backgroundColor: ["#0074D9", "#FF4136", "#2ECC40", "#FF851B", "#7FDBFF", "#B10DC9", "#FFDC00", "#001f3f", "#39CCCC", "#01FF70", "#85144b", "#F012BE", "#3D9970", "#111111", "#AAAAAA"]
      }];

    this.search();
  }

  @ViewChild(BaseChartDirective) chart: BaseChartDirective;

  search() {
    this._tsdbChartByRequestTypeService.TSDB_CHART_BY_REQTYPE_Search(this.clusterId, this.receivingTimeMin ? this.receivingTimeMin.format('YYYY-MM-DD') : "", this.receivingTimeMax ? this.receivingTimeMax.format('YYYY-MM-DD') : "").pipe(timeout(5000)).subscribe(response => {
      if (response && response.length > 0) {
        this.parseData(response);
      } else {
        this.setDefaultChartData();
      }
    },
      error => {
        this.showErrorMessage(error.message);
      });
  }

  parseData(response) {
    this.pieChartLabels = response.map(item => item.reqTypeName);
    this.pieChartData = response.map(item => item.percentage);

    this.chart.update();
    this.updateView();
  }

  setDefaultChartData() {
    this.pieChartLabels = ['Không có dữ liệu'];
    this.pieChartData = [100];

    this.chart.update();
    this.updateView();
  }
}
