import { Component, OnInit } from '@angular/core';
import { JobService } from '../../services/job.service';
import { Job } from '../../models/job.model';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-job-list',
  templateUrl: './job-list.component.html',
  styleUrls: ['./job-list.component.css']
})
export class JobListComponent implements OnInit {
  jobs$: Observable<Job[]> | undefined;
  isLoading = true;
  error: string | null = null;

  constructor(private jobService: JobService) { }

  ngOnInit(): void {
    this.jobs$ = this.jobService.getJobs();
    this.jobs$.subscribe({
      next: () => this.isLoading = false,
      error: (err) => {
        this.error = 'Failed to load jobs. Please try again later.';
        this.isLoading = false;
        console.error(err);
      }
    });
  }
}