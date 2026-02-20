import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgChartsModule } from 'ng2-charts';
import { PriceChartComponent } from './components/chart/price-chart.component';

@NgModule({
  declarations: [PriceChartComponent],
  imports: [CommonModule, NgChartsModule],
  exports: [PriceChartComponent, NgChartsModule]
})
export class SharedModule {}
