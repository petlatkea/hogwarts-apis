<?php

declare(strict_types=1);

namespace App\Http\Controllers;

use App\Exceptions\ResourceNotFoundException;
use App\Repositories\HouseRepository;
use Illuminate\Http\JsonResponse;

final class HouseController extends Controller
{
    public function __construct(private readonly HouseRepository $houses)
    {
    }

    public function index(): JsonResponse
    {
        return response()->json($this->houses->findAll());
    }

    public function show(int $id): JsonResponse
    {
        $house = $this->houses->find($id) ?? throw ResourceNotFoundException::for('House', $id);

        return response()->json($house);
    }
}
