import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-tourist-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './tourist-dashboard.html',
  styleUrl: './tourist-dashboard.scss'
})
export class TouristDashboard {}