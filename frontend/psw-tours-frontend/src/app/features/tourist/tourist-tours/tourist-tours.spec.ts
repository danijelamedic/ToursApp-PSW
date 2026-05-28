import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TouristTours } from './tourist-tours';

describe('TouristTours', () => {
  let component: TouristTours;
  let fixture: ComponentFixture<TouristTours>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TouristTours],
    }).compileComponents();

    fixture = TestBed.createComponent(TouristTours);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
