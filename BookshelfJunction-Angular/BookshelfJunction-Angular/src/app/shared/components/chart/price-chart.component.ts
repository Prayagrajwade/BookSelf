import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';
import { BookPriceHistory } from '../../../books/models/book.model';

@Component({
  selector: 'app-price-chart',
  templateUrl: './price-chart.component.html',
  styleUrls: ['./price-chart.component.scss']
})
export class PriceChartComponent implements OnChanges {
  @Input() priceHistory: BookPriceHistory[] = [];
  @Input() bookTitle = '';

  chartType: ChartType = 'line';

  chartData: ChartData<'line'> = {
    labels: [],
    datasets: []
  };

  chartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: true, position: 'top' },
      tooltip: {
        callbacks: {
          label: (ctx) => ` $${ctx.parsed.y.toFixed(2)}`
        }
      }
    },
    scales: {
      x: {
        display: true,
        title: { display: true, text: 'Timestamp' },
        ticks: { maxTicksLimit: 10, maxRotation: 45 }
      },
      y: {
        display: true,
        title: { display: true, text: 'Price (USD)' },
        ticks: { callback: (v) => `$${v}` }
      }
    },
    animation: { duration: 400 }
  };

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['priceHistory'] && this.priceHistory.length > 0) {
      this.buildChart();
    }
  }

  private buildChart(): void {
    const sorted = [...this.priceHistory].reverse();

    this.chartData = {
      labels: sorted.map(h =>
        new Date(h.recordedAt).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
      ),
      datasets: [
        {
          label: `${this.bookTitle} – Price`,
          data: sorted.map(h => h.newPrice),
          borderColor: '#4f46e5',
          backgroundColor: 'rgba(79,70,229,0.08)',
          fill: true,
          tension: 0.4,
          pointRadius: 4,
          pointHoverRadius: 6,
          borderWidth: 2
        }
      ]
    };
  }
}
