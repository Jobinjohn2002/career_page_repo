import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Job } from '../models/job.model';

@Injectable({
  providedIn: 'root'
})
export class JobService {
  private apiUrl = 'http://localhost:5000/api/jobs';

  constructor(private http: HttpClient) { }

  getJobs(keyword?: string, location?: string, jobFunction?: string): Observable<Job[]> {
    let params: any = {};
    if (keyword) params.keyword = keyword;
    if (location) params.location = location;
    if (jobFunction) params.jobFunction = jobFunction;
    
    return this.http.get<Job[]>(this.apiUrl, { params });
  }

  getJobById(id: number): Observable<Job> {
    return this.http.get<Job>(`${this.apiUrl}/${id}`);
  }
}