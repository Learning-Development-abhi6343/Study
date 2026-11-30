import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PerformanceOptimization } from './performance-optimization';

describe('PerformanceOptimizations', () => {
  let component: PerformanceOptimization;
  let fixture: ComponentFixture<PerformanceOptimization>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PerformanceOptimization],
    }).compileComponents();

    fixture = TestBed.createComponent(PerformanceOptimization);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
