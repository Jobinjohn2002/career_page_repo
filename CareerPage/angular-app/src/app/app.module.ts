import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { JobListComponent } from './components/job-list/job-list.component';
import { ApplyFlowComponent } from './components/apply-flow/apply-flow.component';
import { ScrollspyComponent } from './components/scrollspy/scrollspy.component';

@NgModule({
  declarations: [
    AppComponent,
    JobListComponent,
    ApplyFlowComponent,
    ScrollspyComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    ReactiveFormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }