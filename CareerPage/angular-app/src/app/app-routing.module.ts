import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { JobListComponent } from './components/job-list/job-list.component';
import { ApplyFlowComponent } from './components/apply-flow/apply-flow.component';

const routes: Routes = [
  { path: '', component: JobListComponent },
  { path: 'apply', component: ApplyFlowComponent }, // Simplified route for the apply flow
  { path: '**', redirectTo: '', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }