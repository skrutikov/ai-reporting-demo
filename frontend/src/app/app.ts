import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs';
import { BaseChartDirective } from 'ng2-charts';
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, BaseChartDirective],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  message = '';
  answer = signal('');
  report = signal<any | null>(null);
  isLoading = signal(false);
  savedReports = signal<any[]>([]);

  constructor(private http: HttpClient) {
    const saved = localStorage.getItem('dashboardReports');

    if (saved) {
      this.savedReports.set(JSON.parse(saved));
    }
  }

  get tableRows(): any[] {
    const currentReport = this.report();
    return Array.isArray(currentReport?.data) ? currentReport.data : [];
  }

  get tableColumns(): string[] {
    return this.tableRows.length > 0 ? Object.keys(this.tableRows[0]) : [];
  }

  get barChartData() {
    const report = this.report();

    return {
      labels: report?.data?.labels ?? [],
      datasets: [
        {
          data: report?.data?.values ?? [],
          label: 'Customers',
        },
      ],
    };
  }

  getColumns(rows: any[]): string[] {
    return Array.isArray(rows) && rows.length > 0 ? Object.keys(rows[0]) : [];
  }

  send(): void {
    const text = this.message.trim();

    if (!text || this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.message = '';
    this.answer.set('');

    this.http
      .post<any>('https://localhost:7106/api/chat', {
        message: text,
      })
      .pipe(
        finalize(() => {
          this.isLoading.set(false);
        }),
      )
      .subscribe({
        next: (response) => {
          console.log(response);
          this.report.set(response);
          this.answer.set(response.answer);
        },
        error: (error) => {
          console.error(error);
          this.answer.set('Error while calling backend.');
          this.report.set(null);
        },
      });
  }

  saveReport(): void {
    const currentReport = this.report();

    if (!currentReport) {
      return;
    }

    const updatedReports = [...this.savedReports(), currentReport];

    this.savedReports.set(updatedReports);

    localStorage.setItem('dashboardReports', JSON.stringify(updatedReports));
  }

  clearDashboard(): void {
    this.savedReports.set([]);
    localStorage.removeItem('dashboardReports');
  }
}
