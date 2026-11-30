<?php

declare(strict_types=1);

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class StudentRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, list<string>> */
    public function rules(): array
    {
        return [
            'name' => ['required', 'string'],
            'houseId' => ['required', 'integer'],
            'schoolYear' => ['required', 'integer', 'between:1,7'],
        ];
    }
}
