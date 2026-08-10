import { CommonModule, Location } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TimeFormService } from '../../../../services/forms/time-form.service';
import { InputListComponent } from '../../../../shared/components/input-list/input-list.component';
import { InputListItemComponent, ListItem } from '../../../../shared/components/input-list-item/input-list-item.component';
import { Time } from '../../../../models/time';

@Component({
  selector: 'app-form-time',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    InputListComponent,
    InputListItemComponent,
  ],
  templateUrl: './form-time.component.html',
  styleUrl: './form-time.component.css'
})
export class FormTimeComponent implements OnChanges {
  formGroup: FormGroup;
  
  @Input() dadosIniciais: Time | null = null;
  @Input() opcoesTimes: ListItem[] = [];
  @Input() titulo: string = 'Novo time';
  @Input() salvando = false;
  @Output() onSubmited = new EventEmitter<Time>();

  constructor(
    private readonly timeFormService: TimeFormService,
    private readonly location: Location
  ) {
    this.formGroup = this.timeFormService.criarForm();
    this.formGroup.get('principal')?.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(principal => {
        if (principal)
          this.formGroup.get('timePrincipal')?.setValue('');
      });
  }
  
  ngOnChanges(): void {
    if (this.dadosIniciais)
      this.timeFormService.atualizarForm(this.formGroup, this.dadosIniciais);
  }

  onCancelar() {
    this.location.back();
  }

  onSubmit() {
    if (!this.formGroup.valid || this.salvando) return;
    const time = Object.assign({}, this.formGroup.value) as Time;
    if (this.dadosIniciais?.id) time.id = this.dadosIniciais.id;
    this.onSubmited.emit(time);
  }
}
