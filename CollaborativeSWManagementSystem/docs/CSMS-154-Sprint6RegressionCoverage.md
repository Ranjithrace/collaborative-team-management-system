# CSMS-154 Sprint 6 Regression Coverage Update

## Purpose

This note records the extra Sprint 6 regression coverage added under CSMS-154 after Sprint 6 feature work reached the merged codebase. It is intended to feed the Sprint 6 testing evidence / traceability page.

CSMS-154 is a testing and documentation ticket only. No product feature behavior is implemented here.

## Test execution commands

From the `CollaborativeSWManagementSystem` folder:

```powershell
dotnet build .\CollaborativeSWManagementSystem.sln
dotnet test .\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke"
dotnet test .\CollaborativeSWManagementSystem.sln --filter "Jira=CSMS-154" --logger "trx;LogFileName=csms-154-regression.trx"
dotnet test .\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke" --collect:"XPlat Code Coverage"