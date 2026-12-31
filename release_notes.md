<div class="center">
  <p align=center>
  <img src="media/logo.png" width=50%;>
  <p align=center>
  <span class="description">Robert McAnany 2026</span>
</div>

# Release Notes

Solid Edge Storekeeper is a utility to create, organize, and share standard parts.  It is free and open source and you can read about it [<ins>**Here**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#readme).  

Please note, the program has been used on thousands of our files, but none of yours.  Do not run it on production work without testing on backups first.

Feel free to report bugs and/or ideas for improvement on the [<ins>**Solid Edge Forum**</ins>](https://community.sw.siemens.com/s/topic/0TO4O000000MihiWAC/solid-edge) or [<ins>**GitHub**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper/issues).

## V2027.1

### Property Search

Made several improvements for speed and reliability.  (With assistance from **@Claude**.  Thank you!)

<p align="center">
  <img src="media/property_search_options.png">
</p>

Property search is now almost instantaneous.  The cache only indexes populated properties.  Also, the search can be limited to selected directories, rather than the whole library; since property search is primarily for vendor-style parts, this can reduce search time significantly.  

Previously, creating a cache was optional; now it is required.  After upgrading, click `Update` before your first search.  The first build may take a while; after that, an update only inspects files that have changed.  During an update, `Cancel` changes to a `Stop` button.  Click it to interrupt the update.  Next time you start, it picks up where it left off.

The program tracks settings changes, and notifies you if one causes the cache to go out of date.  You'll know because the `Update` button turns orange, as shown above.  While the program can detect internal changes, it does not check the library itself.  It does show the time of the last update; you can use that to decide when it's time for a refresh.

Duplicate properties, like the two shown above, are supported as before.  However, it is now easier to see which property set (`System` or `Custom`) you are using.  The new format stores the two separately. If you have duplicates, or are starting with a new `Preferences` directory, select your templates and click `Populate` before you click `Update`. Otherwise, your saved properties will work as they are.

### Other

- Fixed some typos and other inconsistencies in the data sets.  (Thank you **@TeeVar**, **@MaxHeuwekemeijer** and **@Claude**!)
- Solid Edge no longer has to be running to start the program.  (Thank you **@TeeVar**!)  The check has been pushed to the processing step, where it belongs.
- The `Scroll to selected` command now scans the entire tree on first use, creating a reverse lookup table; subsequent searches are very fast.  Also, fixed an issue when the selected part's material was not the same as the active material in Storekeeper.
- Implemented collapsible sections for the Readme page.

 
## V2026.1

We'll get right to the updates, but first some exciting news -- Storekeeper has a new **Contributor!**  Our very own **@Seva** added a new part family -- ASME Pipe Flanges.  Can't wait for you to see his handiwork!

Oh, and one more thing.  This release features a few changes and additions to the template and data files.  You'll need those for the program to function correctly.  Any previously-generated models in your `Library` should work fine.  Simply copy those to the `Preferences\Library` folder of the new version.

Now on to those updates...

### ASME Pipe Flanges

Contributed by **@Seva.**  Thank you!

The new dataset covers six common raised-flange types (butt-weld, threaded, etc.), pressure ratings from 150 to 2500 psi, and pipe sizes from 1/2" to 24" NPS.  

<p align="center">
  <img src="media/asme_flange_stud.png">
</p>

The dataset also includes the related fastening studs.  For those, you select the pipe size and the system finds the correct stud automatically.  They are compatible with Storekeeper's Fastener Stack and Auto-Patterning features.

If you work with these components, this is going to save you a *ton* of time!

See the [<ins>**ASME Flange Studs Help Topic**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#asme-flange-studs) for details.

### Updated ISO Data and Templates

Contributed by **@TeeVar.**  Thank you!

Made several improvements, including the addition of a new Polish language dataset, `SE2019_PL`.  Note the Polish and English datasets are otherwise identical and both use the `SE2019` templates.

<p align="center">
  <img src="media/release_notes_2026.1_tree_view_PL.png">
</p>

- Added non-preferred sizes for all standards.  These are identified as such and listed under a separate heading below the preferred sizes in each category.
- Added ISO 1234:1997 - Split pins
- Changed the image background to black for better component visibility.
- Updated all ISO DIN standards to the latest releases (up to 2026.04)
- Fixed values, parameters and variables for some items
- Over 38k items now available

See the [<ins>**Tree Search Options Help Topic**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#tree-search-options) for details.

### PEM Fasteners

Added a selection of PEM fasteners to the database.

<p align="center">
  <img src="media/pem_fasteners.png">
</p>

The models are simplified in a way that avoids interference between the part and its mounting panel.  Note the PEM part number encodes the material.  The SE material should be selected automatically.

### Thread Pitch Rendering

Added adjustment of the thread texture image to better reflect its pitch.  It is only meant to add a bit of realism; there is no functional effect.

<p align="center">
  <img src="media/variable_thread_pitch_example.png">
</p>

Files created with previous versions are not updated.  Only newly-generated parts are affected.  If you have customized standard part templates, see the referenced help topic to apply the change to your files.

See the [<ins>**Creating New Templates Help Topic**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#thread-pitch) for details.

### Dataset Tree Definition File

Changed format from Excel to Xml (Thank you **@SatyenB!**)  The new format is much easier to work with.  Note this change only affects those who need to customize the datasets.  Normal use of the program and its interface have not changed.

The file only defines the organization of the tree.  All part data remains in the companion spreadsheets, where the tabular format is a natural fit.

<p align="center">
  <img src="media/schema_top_level.png">
</p>

If you have customized your dataset in an earlier release, refer to the referenced help topic for instructions to convert from the old format to the new.

See the [<ins>**Editing the Schema File Help Topic**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#editing-the-schema-file) for details.

### Property Search

Improved usability and fixed some bugs (Thank you **@TeeVar**!)

- Added return-to-accept to the search input text box.  
- Fixed an issue in where the `Replace Selected/All` function was adding parts instead of replacing them.  
- Fixed an issue where the `Property Cache` was not properly updating if a file change was detected.

See the [<ins>**Property Search Help Topic**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#property-search) for details.

### Other

- Fixed a regression where character encoding in non-US locales caused a runtime exception at startup (Thank you **@TeeVar**!)
- Updated to the most recent version of OpenMcdf
- Fixed an issue where users running preview code were not notified when the finalized version was released.
- Changed how fastener stack related-component tree locations are specified.  Now, the full path is used (eg. `Solid_Edge_Storekeeper\Ansi_Fasteners\Washer_Flat`).  Previously it was a path relative to the chosen fastener.
- Fixed an issue where a TooltipFormula, when used, had to be the first element in the XML node definition.  Now it can be anywhere within the scope of the node.
- Updated the Readme to note the SE2024 templates have been modified in SE2025.  That is now the earliest SE version that can be used with that dataset.


## V2025.4

We'll get right to the updates, but first some exciting news -- we have a new **Contributor!**  Our very own **@TeeVar** built and donated a massive ISO dataset, compatible back to SE2019.  He also provided a ton of great suggestions to enhance the capabilities of the program and make it easier to use.  Can't wait for you to see his handiwork!

Now, about those updates...

### Fastener Stacks

Added the ability to create fastener stacks -- a grouping that consists of a fastener and related components, such as washers and nuts.  

<p align="center">
  <img src="media/fastener_stack.png">
</p>

The stack styles are pre-configured.  There are eight versions that employ nuts, and four each for thru and blind tapped holes.  Note, you only choose the fastener.  The related components are automatically selected based on the fastener diameter and thread.

<p align="center">
  <img src="media/fastener_stack_configuration.png">
</p>

The program automatically finds the correct length fastener, creates temporary subassemblies of the top and bottom components, and adds and disperses them in turn to the main assembly.  Once you position the parts, they are added to an `Assembly Group` and patterned if applicable.

See the [<ins>**Fastener Stack**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#fastener-stack) section of the Readme for details.

### Alternate Data and Templates

Contributed by **@TeeVar.**  Thank you!

Added new templates created with SE2019 for users who don't use SE2024 or later.  Included are ISO screws, nuts, washers, etc., EN structural steel, and more.  

<p align="center">
  <img src="media/tree_search_SE2019.png">
</p>

Even if you have a newer version of SE, you may still want to use this data set.  **@TeeVar** is an ISO native speaker.  His contribution should be more familiar and useful to those who work with that standard.

See the [<ins>**Tree Search Options**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#tree-search-options) section of the Readme for details.

### Drawings of Standard Parts

Added support for parts with associated drawings.  (Thank you **@Seva!**)

This can be helpful in cases where users work with simple parts, like a pipe with side holes, but still need a basic drawing to send to the shop.

If a file in the templates directory includes a drawing with the same name, the drawing is optionally copied when a new part is created.  It is renamed to match the new part and the links are updated accordingly.  Set the option on the **Tree Search Options** page.

See the [<ins>**Creating New Templates**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#creating-new-templates) section of the Readme for details.

### Material Selection

Concept by **@TeeVar.**  Thank you!

Added the option to have multiple materials available in a single category.  This can dramatically reduce the size of the tree, which eliminates tedious scrolling for the user.

<p align="center">
  <img src="media/select_material.png">
</p>

Select the material from the drop down list.  If an item only has one material defined, it is selected automatically.  If you go to a different item in the tree and its material list contains the currently active material, the selection is retained.  If you attempt to process an item and no material has been selected, the program reports an error.

See the [<ins>**Tree Search Toolbar**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#tree-search-toolbar) section of the Readme for details.

### Favorites

Added the ability to identify commonly used items/sizes, making the tree easier to navigate for routine use.  Added a button on the main toolbar to toggle between `Favorites` and `All Available`.

Make your selections by editing the `Favorite` column in the companion spreadsheets.

See the [<ins>**Tree Search Toolbar**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#tree-search-toolbar) section of the Readme for details.

### Property Cache

Added an option to store property values of files in the library.  Set it on the `Property Search` options dialog.  It is meant to speed up property searches for large libraries.  Previously all files were searched every time.

See the [<ins>**Property Search Options**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#property-search-options) section of the Readme for details.

### Other

- Added the ability to set standard parts name and location interactively (Thank you **@TeeVar!**).  On the toolbar, set the `Save in` option to `Assy Dir` or `Other` to enable it.  Previously that option was set in the spreadsheet.

- Added the ability to use subdirectories in file names (Thank you again **@TeeVar!**).  The file names are specified in the spreadsheet.  To include subdirectories, simply preceed the file name with the directory names, eg. `Fasteners\BHCS\bhcs_%{Name}_%{Length}.par`.

- Added an option to keep the Storekeeper window always on top (Thank you one more time **@TeeVar!**).

- Added a shortcut menu for **Property Search** items  (Thank you yet again **@TeeVar!**).  It includes `Replace selected`, `Open in Solid Edge`, and a couple of others.

- Added `Scroll to selected` to the shortcut menu for **Tree Search** (Thank you **@[Francesco Arfilli]!**).  This can be handy when you need to swap out a given part with another in the same family.

- Added the ability to use special characters (`/`, `*`, `@`, etc.) in Xml tag definitions  (Thank you **@Seva!**).  Normally these are not allowed.  To get around it, special characters are replaced with compatible stand-ins where necessary.  If you look in `Storekeeper.xml`, you may see text like `.XmlComma.` or `.XmlOpeningBrace.`  Those are a couple of the stand-ins just mentioned.

- Temporarily disabled the `Pre-Populate` feature from the previous version (Sorry **@Seva!**).  It is not currently compatible with multiple materials per category.  You can still use the previous version when that feature is needed.

- Moved the options `Always on top` and `Auto pattern` to the main toolbar.  Previously they were on the Tree Search Options page.  The idea was to reduce distraction and save a couple of clicks for these frequently toggled settings.  

- Added a timeout for the `Place Part` command.  It was needed to avoid an infinite loop in the program.  Set it, on the **Tree Search Options** page, to give yourself ample time to constrain the part in the assembly.

## V2025.3

### Replace Part

Contributed by **@[Francesco Arfilli].**  Thank you!

Added the ability to replace selected parts in the assembly.

![Replace Part](media/tree_search.png)

- `Replace selected`  Replaces a selected part in the assembly.
- `Replace all`  Replaces all occurrences of a selected part in the assembly.


### Update Template File in Background

Contributed by **@[Francesco Arfilli]**.  Thank you!

Changed the template updating process for new parts.  The update can now occur in the background.  Set the option on the Tree Search Options dialog.  Running in the background speeds up processing and eliminates the unexplained and confusing presence of a new part file in the interface.

### Pre-populate Library

Added the ability to selectively add items to the library ahead of time. (Thank you **@Seva!**)

![Prepopulate](media/prepopulate_library.png)

To select an item, enable its checkbox.  Checking on a category header selects all items below it.  You can select a category, then de-select any items you don't want included.  Once satisfied with the selection, click `Add to library` to start the process.

See the [<ins>**Pre-Populating the Library**</ins>](https://github.com/rmcanany/SolidEdgeStorekeeper#pre-populating-the-library) section of the Readme for details.

### Other

Fixed an issue where accessing certain file properties was causing an exception.  (Contributed by **@[Francesco Arfilli].**  Thank you!)

The following were all reported by **@TeeVar**.  Thank you!

- Fixed an issue where the form settings were not being saved in certain conditions.

- Fixed an issue where moving the program to a new directory did not allow the user to access the interface to update file locations.  

- Fixed an issue where the program was halting when Solid Edge versions prior to V2020 were being used.

- Fixed an issue where new standard parts were not being saved to the `Library` directory.

- Fixed an issue where commas were replaced with periods in variables and properties.  The fix is somewhat experimental.  Enable the `Allow comma delimiters` on the Tree Search Options dialog to try it.

## V2025.2

### Generate Xml File

Fixed an issue where locales with a comma decimal separator were getting invalid Xml headers, keeping the program from functioning.

### Readme

Added a section with things to consider when creating new templates.

Clarified the fact that the supplied templates were created in SE2024 and cannot be used with older versions.

## V2025.1
Initial release.
