<?php

declare(strict_types=1);

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class CourseRequest extends FormRequest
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
            'schoolYear' => ['required', 'integer', 'between:1,7'],
            'teacherId' => ['required', 'integer'],
        ];
    }
}
