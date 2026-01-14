import { Component } from '@angular/core';

@Component({
  selector: 'app-scrollspy',
  templateUrl: './scrollspy.component.html',
  styleUrls: ['./scrollspy.component.css']
})
export class ScrollspyComponent {
  sections = [
    { name: 'IMPORT YOUR PROFILE', active: true },
    { name: 'PREFERRED LOCATIONS', active: false },
    { name: 'SUPPORTING DOCUMENTS AND URLs', active: false },
    { name: 'CONTACT INFORMATION', active: false },
    { name: 'ADDRESS', active: false },
    { name: 'APPLICATION QUESTIONS', active: false },
    { name: 'E-SIGNATURE', active: false }
  ];
}