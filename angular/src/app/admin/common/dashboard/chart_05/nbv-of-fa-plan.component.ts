import { Injector, Component, Input, OnInit, ViewChild } from '@angular/core';
import { DefaultComponentBase } from "@app/ultilities/default-component-base";
import { ChartType } from 'chart.js';
import { TSDB_NumberOfRequestsByChartRequestServiceProxy } from '@shared/service-proxies/service-proxies';
import { timeout } from 'rxjs/operators';
import { BaseChartDirective } from 'ng2-charts';

@Component({
  selector: 'nbv-of-fa-plan',
  templateUrl: './nbv-of-fa-plan.component.html',
})
export class NBVOfFaInPlanComponent extends DefaultComponentBase implements OnInit {
  constructor(
    injector: Injector,
    private _tsdbNumberOfRequestsByChartRequestService: TSDB_NumberOfRequestsByChartRequestServiceProxy,
  ) {
    super(injector);
  }

  @Input() barChartOptions: any = {
    responsive: true,
    plugins: {
      datalabels: {
        display: false,
      },
      legend: {
        position: 'top',
      },
      title: {
        display: true,
        text: 'Chart.js Line Chart'
      },
    }
  };
  barChartLabels: string[] = [];
  barChartType: ChartType = 'line';
  barChartLegend = true; // Enable legend
  chartColors: any[] = [
    { backgroundColor: "#1BABF7" },
    { backgroundColor: "#F68709" },
  ];

  @Input() barChartData: any[] = [];
  allMonthsData: number[] = []; // Declare the property

  ngOnInit(): void {
    const allMonths = ['Tháng 1', 'Tháng 2', 'Tháng 3', 'Tháng 4', 'Tháng 5', 'Tháng 6', 'Tháng 7', 'Tháng 8', 'Tháng 9', 'Tháng 10', 'Tháng 11', 'Tháng 12'];
    this.allMonthsData = Array(12).fill(0); // Initialize with 12 zeros

    const currentMonth = new Date().getMonth();
    const firstFiveMonthsData = this.allMonthsData.slice(0, currentMonth + 1);
    const restOfMonthsData = this.allMonthsData.slice(currentMonth + 1);

    this.barChartLabels = allMonths;
    this.barChartData = [
      {
        data: firstFiveMonthsData,
        label: 'Tổng yêu cầu',
        fill: false,
        borderColor: '#536878'
      },
      {
        data: [...Array(currentMonth).fill(null), ...restOfMonthsData],
        label: 'Tổng yêu cầu (Dự đoán)',
        fill: false,
        borderDash: [5, 5],
        borderColor: '#91a3b0'
      }
    ];

    this.search();
  }

  @ViewChild(BaseChartDirective) chart: BaseChartDirective;

  search() {
    const currentYear = new Date().getFullYear();

    this._tsdbNumberOfRequestsByChartRequestService.NumberOfRequestsByChart(currentYear, 1).pipe(timeout(50000)).subscribe(response => {
      if (response && response.length > 0) {
        this.parseData(response);
      }
    },
      error => {
        this.showErrorMessage(error.message);
      });
  }

  parseData(response) {
    // Reset allMonthsData to 12 zeros before updating with response data
    this.allMonthsData = Array(12).fill(0);

    // Update allMonthsData with values from the response
    response.forEach((item, index) => {
      if (index < 12) {
        this.allMonthsData[index] = item.numsRequest;
      }
    });

    // Update the data for the chart
    const currentMonth = new Date().getMonth();
    const firstFiveMonthsData = this.allMonthsData.slice(0, currentMonth + 1);
    const restOfMonthsData = this.allMonthsData.slice(currentMonth);

    this.barChartData = [
      {
        data: firstFiveMonthsData,
        label: 'Tổng yêu cầu',
        fill: false,
        borderColor: '#536878'
      },
      {
        data: [...Array(currentMonth).fill(null), ...restOfMonthsData],
        label: 'Tổng yêu cầu (Dự đoán)',
        fill: false,
        borderDash: [5, 5],
        borderColor: '#91a3b0'
      }
    ];

    this.chart.update();
    this.updateView();
  }
}