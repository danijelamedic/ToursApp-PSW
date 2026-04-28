import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TouristHome } from './tourist-home';

describe('TouristHome', () => {
  let component: TouristHome;
  let fixture: ComponentFixture<TouristHome>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TouristHome],
    }).compileComponents();

    fixture = TestBed.createComponent(TouristHome);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
