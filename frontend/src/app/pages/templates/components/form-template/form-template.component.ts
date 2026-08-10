import { Component, EventEmitter, Input, OnChanges, Output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TemplateFormService } from '../../../../services/forms/template-form.service';
import { InputSeletorListComponent } from '../../../../shared/components/input-seletor-list/input-seletor-list.component';
import { Template } from '../../../../models/template';

@Component({
  selector: 'app-form-template',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule, InputSeletorListComponent],
  templateUrl: './form-template.component.html',
  styleUrl: './form-template.component.css'
})
export class FormTemplateComponent implements OnChanges {
  formGroup: FormGroup;

  @Input() dadosIniciais: Template | null = null;
  @Input() titulo = 'Novo template';
  @Input() salvando = false;
  @Output() onSubmited = new EventEmitter<Template>();

  constructor(private readonly templateFormService: TemplateFormService) {
    this.formGroup = this.templateFormService.criarForm();
  }

  ngOnChanges(): void {
    if (this.dadosIniciais)
      this.templateFormService.atualizarForm(this.formGroup, this.dadosIniciais);
  }

  onSubmit() {
    if (!this.formGroup.valid || this.salvando) return;
    const template = Object.assign({}, this.formGroup.value) as Template;
    if (this.dadosIniciais?.id) template.id = this.dadosIniciais.id;
    this.onSubmited.emit(template);
  }
}
