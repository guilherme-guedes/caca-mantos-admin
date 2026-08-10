import { Injectable } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Loja } from "../../models/loja";

@Injectable({
  providedIn: 'root'
})
export class LojaFormService {

  constructor(private fb: FormBuilder) {}

  criarForm(loja?: Partial<Loja>): FormGroup {
    return this.fb.group({
      id: [loja?.id],
      nome: [loja?.nome || '', [Validators.required, Validators.minLength(3)]],
      identificador: [loja?.identificador || '', [Validators.required, Validators.minLength(3)]],
      ativa: [loja?.ativa ?? true],
      parceira: [loja?.parceira || false],
      times: [loja?.times || []],
      templates: [loja?.templates || []]
    });
  }

  atualizarForm(form: FormGroup, loja: Loja): void {
    form.patchValue({
      ...loja,
      times: loja.times ?? [],
      templates: loja.templates ?? []
    });
  }
}
