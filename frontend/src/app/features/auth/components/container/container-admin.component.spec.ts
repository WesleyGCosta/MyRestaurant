import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ContainerAdminComponent } from './container-admin.component';

describe('ContainerAdminComponent', () => {
  let component: ContainerAdminComponent;
  let fixture: ComponentFixture<ContainerAdminComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContainerAdminComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ContainerAdminComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
