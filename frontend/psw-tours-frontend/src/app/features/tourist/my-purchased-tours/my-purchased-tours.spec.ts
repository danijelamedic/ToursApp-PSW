import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyPurchasedTours } from './my-purchased-tours';

describe('MyPurchasedTours', () => {
  let component: MyPurchasedTours;
  let fixture: ComponentFixture<MyPurchasedTours>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MyPurchasedTours],
    }).compileComponents();

    fixture = TestBed.createComponent(MyPurchasedTours);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
