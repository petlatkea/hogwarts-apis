<?php

declare(strict_types=1);

namespace App\Http\Controllers;

use App\Exceptions\ResourceNotFoundException;
use App\Http\Requests\TeacherRequest;
use App\Repositories\TeacherRepository;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;

final class TeacherController extends Controller
{
    public function __construct(private readonly TeacherRepository $teachers)
    {
    }

    public function index(): JsonResponse
    {
        return response()->json($this->teachers->findAll());
    }

    public function show(int $id): JsonResponse
    {
        $teacher = $this->teachers->find($id) ?? throw ResourceNotFoundException::for('Teacher', $id);

        return response()->json($teacher);
    }

    public function store(TeacherRequest $request): JsonResponse
    {
        $teacher = $this->teachers->create($request->validated());

        return response()->json($teacher, 201, ['Location' => "/api/teachers/{$teacher->id}"]);
    }

    public function update(TeacherRequest $request, int $id): JsonResponse
    {
        $teacher = $this->teachers->update($id, $request->validated())
            ?? throw ResourceNotFoundException::for('Teacher', $id);

        return response()->json($teacher);
    }

    public function destroy(int $id): Response
    {
        if (! $this->teachers->delete($id)) {
            throw ResourceNotFoundException::for('Teacher', $id);
        }

        return response()->noContent();
    }
}
