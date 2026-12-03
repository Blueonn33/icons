# Testing Requirements

## Functional Requirements Specification: `IconService`

### 1. Overview
`IconService` manages core business logic for icon entities, including retrieval, creation, modification, deletion, sorting, pagination, and user gamification progression (`Elixir` and rank updates). Unit tests serve as executable specifications documenting the expected system behavior.

---

### 2. Functional Requirements

#### FR-01: Retrieve Total Icons Count (`GetIconsCountAsync`)
* **FR-01.1:** The system shall return the exact total number of icons stored in the repository when icons exist.
* **FR-01.2:** The system shall return `0` when no icons exist in the repository.

#### FR-02: Delete an Icon (`DeleteIconAsync`)
* **FR-02.1:** The system shall validate the icon identifier (`id`). If `id <= 0`, the system shall immediately return `false` without querying the repository.
* **FR-02.2:** If `id > 0` but no matching icon is found in the repository, the system shall return `false` without invoking deletion or persistence operations.
* **FR-02.3:** When a valid, existing icon is found, the system shall mark the entity for deletion, persist changes via `SaveAsync()`, and return `true`.

#### FR-03: Update an Icon (`UpdateIconAsync`)
* **FR-03.1:** The system shall validate the icon identifier (`id`). If `id <= 0`, the system shall immediately return `false` without querying or updating the repository.
* **FR-03.2:** If `id > 0` but the icon does not exist in the repository, the system shall return `false` without modifying or saving data.
* **FR-03.3:** When a valid, existing icon is found, the system shall update its `Title`, `Description`, and `ImageUrl` from the input model, persist changes via `SaveAsync()`, and return `true`.

#### FR-04: Add a New Icon & User Progression (`AddIconAsync`)
* **FR-04.1:** Before creating an icon, the system shall verify that the author (`UserId`) exists via `UserManager`. If the user does not exist, the system shall throw a `KeyNotFoundException` with the message `"Потребителят не е открит"` and abort repository persistence and rank updates.
* **FR-04.2:** When the author exists, the system shall add the new icon to the repository, increase the user's `Elixir` balance by `20` points, trigger rank recalculation via `UpdateRankAsync`, and persist all changes.

#### FR-05: Retrieve Icon Details (`GetIconByIdAsync`)
* **FR-05.1:** If the requested icon identifier is `<= 0`, the system shall return `null` without querying the repository or `UserManager`.
* **FR-05.2:** If no icon matches the given identifier in the repository, the system shall return `null` without querying `UserManager`.
* **FR-05.3:** If the icon exists but its associated creator (`UserId`) cannot be found in `UserManager`, the system shall return `null`.
* **FR-05.4:** When both the icon and its creator exist, the system shall map icon metadata, creator details (including rank image), reviews, and sources into `IconDetailsViewModel`.
* **FR-05.5:** If the icon has no reviews, the system shall calculate `AverageRating` as `0` and return an empty reviews collection.
* **FR-05.6:** If the icon has reviews, the system shall compute `AverageRating` based on the review ratings and include the mapped reviews in the response.

#### FR-06: Retrieve Top 3 Icons (`GetTop3IconsAsync`)
* **FR-06.1:** When the repository returns no icons, the system shall return a non-null `Top3IconsViewModel` containing an empty `Top3Icons` collection.
* **FR-06.2:** When icons are returned by the repository, the system shall map their core metadata (`Id`, `Title`, `ImageUrl`) and author details (`UserId`, `Username`, `UserProfilePictureUrl`) into `Top3IconsViewModel`.

#### FR-07: Retrieve All Icons by User (`GetAllIconsByUserIdAsync`)
* **FR-07.1:** The system shall verify the existence of the user by `userId`. If the user does not exist, the system shall throw a `KeyNotFoundException` with the message `"Потребителят не е открит"` without querying the icon repository.
* **FR-07.2:** When the user exists but has created no icons, the system shall return an empty collection.
* **FR-07.3:** When the user exists and has created icons, the system shall return a mapped collection of `IconUserProfileViewModel` items containing each icon's `Id`, `Title`, `ImageUrl`, and `UserId`.

#### FR-08: Retrieve Sorted, Filtered, and Paginated Icons (`GetAllIconsSortedAsync`)
* **FR-08.1:** When no icons match the query, the system shall return an `IconsAllViewModel` with an empty `GetAllIcons` paginated list while preserving the requested `Sort` and `SearchTerm` values.
* **FR-08.2:** When `searchTerm` is omitted (`null`), the system shall retrieve all sorted icons from the repository, paginate them according to `pageIndex` and `pageSize`, and set `SearchTerm` to `null` in the returned model.
* **FR-08.3:** When a `searchTerm` is provided, the system shall forward both `sort` and `searchTerm` to the repository query, paginate the matching results, and preserve `SearchTerm` in the returned `IconsAllViewModel`.