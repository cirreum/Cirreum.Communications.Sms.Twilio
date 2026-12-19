# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- `SendBulkAsync` sends from the `from` number the caller passes. It used the configured `ServiceId` instead
  when there was one. The configured sender is now used only when the caller passes neither `from` nor
  `serviceId`; a configured `ServiceId` still takes priority over a configured `From`.

## [1.0.40] - 2026-12-14

### Updated

- Updated NuGet packages (.NET 10.0.16 security servicing wave).

## [1.0.39] - 2026-12-02

### Updated

- Updated `Twilio` to 8.2.1.

## [1.0.38] - 2026-11-29

### Updated

- Updated NuGet packages (.NET 10.0.15 servicing wave).

## [1.0.37] - 2026-10-25

### Updated

- Updated NuGet packages.

## [1.0.36] - 2026-08-29

### Updated

- Updated NuGet packages.

## [1.0.35] - 2026-08-25

### Updated

- Updated NuGet packages.

## [1.0.34] - 2026-08-24

### Updated

- Updated NuGet packages.

## [1.0.33] - 2026-08-17

### Updated

- Updated NuGet packages.

## [1.0.32] - 2026-08-04

### Updated

- Updated NuGet packages (Cirreum spine 4.2.0 wave: `Cirreum.Contracts` 4.2.0 / `Cirreum.Domain` 4.2.0 and current patch releases).

## [1.0.31] - 2026-07-29

### Updated

- Updated NuGet packages.

## [1.0.30] - 2026-07-20

### Updated

- Updated NuGet packages.

## [1.0.29] - 2026-07-19

### Updated

- Updated NuGet packages.

## [1.0.26] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.25] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.24] - 2026-05-07

### Updated

- Updated NuGet packages.

## [1.0.23] - 2026-05-01

### Updated

- Updated NuGet packages.
