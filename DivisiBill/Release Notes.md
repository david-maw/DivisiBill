# Version 6.4.9

## Launch Venmon

When you request a payment breakdown by tapping on a participant on the Totals page there's a new "Launch Venmo" button. Each person record now has a "Venmo ID" field - if you fill this out Venmo will be launched with that person selected so you can send a payment, or a request for one, directly to them, otherwise you must select the correct person in Venmo.

In the venmo user interface the ID is found below the user's picture and name, normally it begins with an "@" sign.

# Version 6.4.8

## Improve Swipe Item Icons

Pages containing lists (except the list of items) allow you to swipe individual items left or right. The icon they show when you do that used to be small and hard to read, it is now larger and in a contrasting color.

## Protect Venue List Entry for Current Meal

You cannot delete or assign the venue  assigned to the current meal, if you try to do so you will receive a message explaining why you may not do what you are attempting.

## Add Restore Original Image Command

The Image page menu now includes a "restore image" command which will restore the image that was in use when the page was opened. The command is only available if the image has been changed.

## Prevent Trivial Bills From Persisting

A bill must have a non-zero subtotal before we bother saving it automatically because it is too old to continue editing.

# Version 6.4.7

## Improve Person List Status Icon

The person list icon that shows when a person is included in the current bill is now updated correctly whenever the list of participants changes or the whole bill does. Double tapping on the icon switches to the Totals page.

# Version 6.4.6

## Add a Person List Status Icon

The person list now shows an icon when the person is included in the current bill.

## Refine Person Names

Where a person's nickname matches their first name or is not set the name is now displayed more simply as the first name followed by the middle and last names if there are any. Parentheses are only used when a nickname different to the first name is specified.

## Restore Android Contacts App

When adding a new person it is once again possible to select a Contact in Android to initialize the person data from. When you add a new person you can still enter their name and email address, but you can also select a contact to copy that information from.

# Version 6.4.5

## Stop using Android Contacts App

When adding a person it was possible to select a Contact in Android to initialize the person data from. New security requirements in Android 17 mean this is temporarily unavailable. This change removes the ability to select a contact (though there is nothing to prevent you from manually copying data from the Contacts app and pasting it into DivisiBill. When you add a new person you can still enter their name and email address, but you have to do it manually.

# Version 6.4.4

## Clarify startup status and license reporting

The startup progress messages now distinguish missing, valid, and invalid purchase states, not just the presence or absence of a purchase.

## Improve OCR Purchase Flow

Additional purchased scans are now reflected in the settings page immediately after purchase rather than waiting for the next OCR operation.

# Version 6.4.3

## Security Problem

A security problem has been corrected.

# Version 6.4.2

## Improved Sharer Buttons on Items Page

The participant name text can now use more of each participant button on the Items page, so when there are many participants in a bill more of each individual name is visible.

## Android Status Bar Matches Title Bar

The app now shows what looks like an extra tall title bar with the Android status icons at the top.

## The Initialization User Experience has Improved

Messages now all refer to bills not meals and tapping anywhere on the page will pause or resume initialization. Individual messages are clearer and more concise and the licensing check now indicates what licenses it did, or did not, find.

## Show MAUI Version in About Page

The MAUI version used to build the application (currently 11.0.0) is now shown on the "About" page.

# Version 6.4.1

## Upgrade to .NET 11

The application infrastructure has been upgraded to .NET 11. This should make no functional difference except that a few actions will be slightly faster.

## Improved Bill Summary

A bill summary shows when you double-tap a bill in a list of bills. It already contained a  list of participants, it now also contains a scrollable list of items on the bill.

# Version 6.3.40

## Change Venue Deletion

When you delete a venue the next one in the list will be selected and centered on the page.

## Select a Newly Added Venue

When a venue is added (from one of the venue list pages) the newly added venue will now be selected. Also, the 'scroll up/down one page' buttons were not working - this has been corrected.

# Version 6.3.39

## Allow Bill Group Selection

A bill list clustered by venue can now show a "group selection" icon indicating whether any bills are selected for that venue. The group selection icon shows whenever the "selection mode" is in use and tapping on it either selects or deselects every bill for that venue.

## Correctly Select Help Topics

Although the correct help topic was always highlighted, sometimes it was not shown automatically. Links within the same page did not always work. These issues have been corrected.

# Version 6.3.38

## Track Selection in Meal Summary Groups

When grouping bills by venue and allowing multiple selection, if any bills in a group are selected, the number selected is now shown in the group header. The selected count is shown as "N of" before the existing count of bills in the group, for example "(5 of 9)".

# Version 6.3.37

## Do Not Delete OCR License Prematurely

If DivisiBill was restarted and found an OCR license with no scans left, it would delete it. The deletion is not necessary until a new license is purchased so it is now deferred until then.

## Venue List Improvements

Sometimes the venue list would scroll up and down by itself. It's not clear what triggers this but the mechanism used to select the initial venue has been changed to try and eliminate it.

## Set TipOnTax on Default Bill

The default bill created after a new install of DivisiBill now has TipOnTax set, just so it doesn't show a "non default" warning.

## Stop Using ImageSharp

It works perfectly well on Windows but requires a license at build time, which is unacceptable for an open source project.

## Do Not Include Fake Bills in Archive Count

When archiving bills, the count of bills to be archived now excludes any fake bills that were created because there were no bills stored on disk. Previously they were included in the count but could not actually be archived, which was not intended.

# Version 6.3.36

## Select Default Bill Correctly

If the current bill is too old to continue with when starting the app, we select the most recent bill from the closest venue to the current location. This means we must wait for the current location discovery process to complete before doing that. The previous release did not always wait long enough, so the wrong default bill could be selected.

# Version 6.3.35

## Add Support for One-time Pro License Purchase

It is now possible to acquire a one-time Pro license instead of an annual subscription. The one-time license enables exactly the same features as a subscription and is valid for the current version and all future versions of DivisiBill. These are especially useful for license testing, which is not a concern for most users, for whom a subscription is a much better deal.

## Speed Up Initialization

Location evaluation is now done in parallel with application initialization since it is not needed right away. This shortens the elapsed startup time by several seconds.

## Correct Minor Location Issue

When location was not in use remote-only bills showed as "close" instead of showing nothing at all, this has been corrected.

## Correct Archive/Restore

Restoring from an archive containing alias entries (which is rare) could fail, this change corrects that.

## Improve Initial Handling

The behavior of DivisiBill after a clean install has been tidied up. A variety of minor issues have been eliminated.

# Version 6.3.34

## No User Visible Changes

This release enhances security and improves various diagnostics but there are no user visible changes.

# Version 6.3.33

## Failure to Purchase Licenses

Attempts to buy subscriptions or OCR licenses always failed, this version corrects that.

# Version 6.3.32

## Improved License Checking

Licenses are now checked periodically in the background so unless a licensed DivisiBill is not used in more than a week it should be possible to speed initialization by leaving it running. Normally no license check will be needed when it is revisited. You can force a license check by shutting it down and restarting it.

## List Saved Bills by Name

This was showing a list of bills by default, once again it shows a list of venues with bills clustered together below each venue. You can expand the list of bills for a venue and if there are too many to show inline a button to show them on another page appears.

## Improve Archive Restore

The restore operation now shows a message if any bills were not restored because they were duplicated (another bill that was created in the same second is present). The message says how many and what the first few were.

Archive selection on Android  now identifies more files as archives.

The meaning of the "Only Related People and Venues" option was reversed during a restore. This has been corrected and it now means that only people and venues that are referenced by the selected bills will be archived or restored.

It is now possible to control both archive and restore of bill images independently (previously the control only applied to archiving, restore always restored images for selected bills if there were any).

## Improve Camera Page Navigation

After switching to the Camera page from most other pages it was impossible to just use a 'back' action to exit to the Image page. Doing so would just pop back to the camera page immediately. This has been corrected. Simply exiting the Camera page in these circumstances will bring up the image page with the image unchanged.

## Allow Camera Switching

If more than one camera is available the Camera page allows the user to switch between cameras, the camera name is shown on the page.

## Flashlight Option on Camera Page

The camera page now has a flashlight toggle icon to turn the camera light on or off. The icon is only enabled if the camera supports a flashlight.

## New Licenses Page

Purchasing a Professional Subscription or OCR license is now initiated by using the button on the Settings page, which directs the user to a dedicated licenses page that defines exactly what an OCR license or a subscription does and costs.

## Assign Location When Using a Venue

Venues with no assigned location were not getting one assigned when they were used and the current location was known. This has been corrected.

# Version 6.3.31

## Improve Help Page Navigation

Moving back from the help pages could briefly show a blank page before returning to the app. This happened because the Android WebView retains an internal `about:blank` history entry inserted by MAUI. The history is now cleared after the help page loads, so back navigation exits the help pages cleanly.

# Version 6.3.30

## Android Material3 UI

Android has a new user interface standard called Material3, this change implements it in DivisiBill. The main impact is that data entry fields are now surrounded by boxes so they take a little more vertical space.

The most significant change is on the Properties page which was substantially reorganized to accommodate the changed dimensions. Other pages that needed some reorganization include Data Management, Settings and Properties.

## Handle Amounts Greater Than 999.99

Entering an amount of 1000 or more would fail because it would be updated to (for example) "1,000" and the comma would then cause the format to be tagged as invalid. This has been corrected.

## Update Properties

When a new bill was selected the Properties page would continue to show the old one, that has been corrected.

# Version 6.3.29

## Update "Help"

The help subsystem has been brought up to date with the software.

# Version 6.3.28

## Improve Drag and Drop Interface

Drag and drop can be used to reorder items and participants (on the Totals page). It is now easier to see what is being dragged.

## Grey Out Totals Actions

The various navigation bar actions on the Totals page are now grayed out when they are not appropriate. For example, the delete icon is grayed if there are no participants to delete and the "Clear Filter" menu choice is grayed out if we are not filtering for any participant.

## Correct the Unallocated Amount

When the last participant was deleted their costs were not added to the unallocated amount. This has been corrected.

# Version 6.3.27

## Allow Drag and Drop to Reorder Participants

You can now use drag and drop to reorder the participants list on the Totals page. When that is done the order of assignment buttons on the items page will change and the list will be sequenced from 1, so some participant numbers will change.

## Enable Bills Page Delete Icon

When the list is in multiple selection mode the delete icon is enabled regardless of whether any bills are selected for deletion.

# Version 6.3.26

## Allow Drag and Drop to Reorder Items

It is now possible to press and hold on an item in the Items page then drag it to another location in the item list and drop it there.

## Auto gray-out for Toolbar Commands

Icons and menu items are now grayed out when they are not appropriate on a number of pages. Previously those options simply did not respond, so there's no functional change, just a more intuitive user interface.

## Restore Settings Option 

When restoring an archive from the Data Management page you can now elect whether or not to restore program settings. Additionally, the messages used when archiving or restoring are improved.

## Import using Share or Open With

Previously importing an archive using "share" or "open with" would import bills but not the corresponding people or venues, this has been corrected.

## Fault After "Exit"

In rare cases after using "Exit" to shut down DivisiBill, restarting it shortly thereafter would fail. Subsequent attempts to start it were fine. This has been corrected.

# Version 6.3.25

## Correct Status Bar Color

The status bar at the top of each page was showing up red instead of matching the in-use theme (dark or light). This has been corrected.

## Prevent Crash With Back Button

Pressing the back button during initialization could cause a fault. It now correctly just requests another press to end the program.

## Improve Venue Name Error Reporting

When a new Venue is being created or an existing one edited the error message makes it clear when a duplicate name is proposed.

This change also eliminates the "fake" back button on the right of the page in favor of the real one on the left.

# Version 6.3.24

## Licensing Explanations

Until you have viewed the licensing information the "Purchase Pro Subscription" button is replaced by a "Pro Subscription Information" button.

# Version 6.3.23

## Correct Purchase OCR

It was not possible to purchase OCR scans, that has been corrected.

# Version 6.3.22

## Improved Help Formatting

The boxes surrounding page images are now consistent in shape and stroke width and fit the images exactly (previously they could have space between them and the image).

# Version 6.3.21

## Help Index Improvement

Selecting the 'Help Index' choice from the flyout now opens the help text at the list of pages.

## Follow Application Theme

The release notes and help pages now follow the application theme, previously they always had a black background with white text.

## Improve Release Notes Page

The release notes are now visible within the help system as well as on their own page and are consistently formatted in both places.

# Version 6.3.20

## Image Rotation

The image page now has an icon to allow an image to be rotated if it happens to be oriented incorrectly.

## Improve Help

The "Total of Rounded" help text has been enhanced to better explain the value.

# Version 6.3.19

## Improve Venue Edit 'Undo' Command

The command now reliably restores the location (or lack of it) and notes as well as the name.

## Improve Venue Help

Various improvements have been made to venue related help, some clarifications but mostly adding links to other pages where appropriate. Also, the venue list help page is now located correctly by the 'Help' command.

# Version 6.3.18

## Improved Venue Search

The search for nearby venues on the venue edit page has been improved to show the distance to each possible venue.

# Version 6.3.17

## Improved Search Behavior

The 'Search' button on the venue edit page now returns the closest restaurants in order of distance, which has a better chance of returning the one you want at the start of the list.

Also, if the response to an attempt to search for nearby venues is slow, you now have an opportunity to cancel the query.


# Version 6.3.16

## List of nearby Venues

A "search" button has been added to the venue edit page so that you can request a list of the names of nearby venues. This can save time, especially when adding a new venue. To use it, tap the search button, then tap the name closest to what you want and edit it  as needed.

# Version 6.3.15

## New Venue Handling

The handling of new venue creation has been improved in several ways.

The "No Local Stored Bills" message is no longer shown for a new or renamed venue as it is the normal, expected case.

Venue locations are set automatically and can be edited by double tapping on the location. Previously venue location changes could be made but they were not saved.

Setting the venue location from the map after changing the venue name no longer reverts the name back to its original value.

## 'Adjust Total' UI Improvements

The 'Target' field gets focus when the popup is opened.

# Version 6.3.14

## Enhance Manage Data Page

The bill count now shows either the number of bills that are archive candidates or the number that are restore candidates.

It is possible to cancel an archive selection if you decide not to use it.

When an archive is done we remember the newest file archived so that future archive runs can optionally start from the same day. This may occasionally lead to the same bill being archived twice but better that than not at all. 

## Implement 'Adjust Total'

The items and Totals page menus now both contain an 'Adjust Total' selection which allows you to add an adjustment to the bill to make the after-tax amount come to a value you specify. This can be useful when aligning an itemized bill with a credit card amount, for example.

Selecting this menu item will open dialog to allow you to specify what your target number is. Tap 'Done' when you are satisfied, and a line item for 'Adjustment' will be added with its cost shared proportionally between participants.

# Version 6.3.13

## Status Bar Color

The Android status bar could be colored red when automatically switching to the release notes during startup. This has been corrected, the release notes status bar now matches the notes.

## Release Notes and Help Theme

The release notes and help pages now follow the application theme, previously they always had a black background with white text.

# Version 6.3.12

## Improve Properties Page UI

The line corresponding to the item being edited is now bold as well as being enlarged slightly.

Whenever a numeric input field is tapped the number within it is selected and the on screen keyboard is shown so you can simply type a new number without having to delete the existing one first.
 
To dismiss the on screen keyboard tap the return button; this may be labeled "done" or have a symbol on it, often a check mark (<u>&#xF012C;</u>).

## Correct Android Status Bar

The Android status bar is the top line of the screen containing small icons. It would often show up with a purple background, this has been corrected:

- On the startup page it shows as red with icons matching text colors so as to be as unobtrusive as possible.
- On the help page it shows as black with white icons to match the help text.
- On other pages it matches the theme of the application (either black or white background with white or black icons).

# Version 6.3.11

## Clarify Pro Subscription

The help for the subscription feature on the Settings page has been reworded to make it clearer that it is an optional annual subscription and to emphasize its benefits. 

## Handle User Changing

Occasionally a user will change the Play Store identity used on their device, this is a very rare situation, but it is allowed. When this happens most of the locally persisted data will not change, but the user identity stored with any license should override the one stored with the app so that the new user's cloud storage is accessible. 

## Improve Items Page Layout

There is more space around the individual shares count buttons (the ones that show up when you long-press a participant button).

## Disable Restore Button

Sometimes the archive Restore button on the "Manage Data" page would remain enabled even after the selected archive was "forgotten".

## Current Venue Settings

The current venue was not always being identified in the list of venues. This has been corrected. Also, venue renaming (especially of the current venue) has been made more reliable.

# 6.3.10

## Allow Clear to be Undone

The report page clear button now saves the cleared text so it can be restored using the "UnClear" button (which appends the cleared text to the end of whatever is there).

# 6.3.9

## Show Simple Coupon Amount

A bill with coupons applied after tax would show an incorrect value for the sum of the coupons (it was actually showing what the coupon would be worth before tax). The sum of any coupons is once again shown.

## Android 'Send To' and 'Open With'

You can now send or open zip or xml files to DivisiBill, if they are archived DivisiBill data it will open them and permit them to be restored much as the restore from the Data Management page does.

# 6.3.8

## Archive Restore of Old Archives

Restoring an archive created before 6.3.7 would fail to restore bills (people and venues were fine). This has been corrected but any archives created with 6.3.7 will need to be re-created using 6.3.8 or later in order to restore bills correctly.

# 6.3.7

## Allow "Retry" Option

The initial web request waits for 30s between failed calls, it is now possible to retry the call without waiting by tapping the "Retry" button. The existing "Give Up" button is unchanged.

# 6.3.6

## Mail a Bill Archive

Instead of a bill explanation and a bill image (if there was one) being attached to an email message, we now attach an explanation and a bill archive. The archive is a zip file holding any bill image and also an xml representation of the bill, its participants and its venue. The attached archive can be used with the restore function on the data management page to load the bill and any image to another instance of DivisiBill.

# 6.3.5

## Item Insert Changes

When inserting an item on the items page it will now be inserted after the selected item (it was previously inserted before the selected item). If no item is currently selected the new item will be added at the end of the list. The new item will be selected once it has been added.

If you want to insert an item before the first one, select the first one, insert the new item, then delete the first one. The selection will switch to the new item and tapping "Undelete" will restore the former first item after the new one.


## Handle Obscure Coupon Scenario

The process of calculating fair shares of a bill was failing when the total amount of an after-tax coupon exceeded the bill amount (which has never been seen in practice) and the user was tipping on tax.

In general, the idea is to distribute costs based on the amount a participant purchased and to tip on the amount that was ordered, regardless of any coupon which might be used to reduce the final total. However, there's an exception to that rule when tipping on tax. Because a coupon causes the taxable amount to go down it causes the tax, and thus the tip, to go down.

# 6.3.4

## Correct Error Browsing to Image

The Image browse command was not working, this has been corrected.

# 6.3.3

## Pan the Screen When Performing Data Entry

Sometime, the on screen keyboard would cover the data input fields, this change corrects that.

## Speed Up Page Loading

Several pages (Totals, People, Items, People Lists and venue Lists) have been optimized to speed them up a little. The only functional changes are minor  formatting enhancements.

## Handle Requests to Display Payments on an Item

Requesting a payment summary from a specific item now presumes you intend it for the first sharer of that item unless you are filtering for a particular participant in which case they are assumed to be the target.

# 6.3.2

## Correct Swipe Behavior

Swipe on Lists of Bills, People, Venues, Venue Lists, People lists  and Totals were not working,due to a bug in .NET 10,  this has been corrected.

## Make Status Bar Visible

The status bar (the purple area at the top of each page) is currently always visible in .NET 10. Since it is there, this change shows the status bar icons in it all the time rather than requiring a swipe down to show them.

## Handle Empty Item lists Cleanly

A new install with cloud access enabled could fault if there were no stored person or venue lists, this has been corrected.

## Restore Improvements

The activity indicator was typically scrolled off the end of the page and thus not visible - it is now larger and overlaid on the center of the page regardless of scrolling. 

Restoring an archive and requesting existing items be deleted first could crash on a new install because it would attempt to use a bills folder that did not exist yet. This has been corrected.

## Bill List Remote Images

The bill list no longer shows the status of remote images if remote access is not allowed.

# 6.3.1

## Upgrade to .NET 10

The application infrastructure has been upgraded to .NET 10. This should make no functional difference except that a few actions will be slightly faster.

# 6.2.45

Improvements to Archive and Restore

Various minor improvements and corrections have been made to the archive and restore experience and to the user interface on the Manage Data page:

- To cancel the current archive selection without using it, simply tap the Select button and cancel out of the resulting dialog.
- The dates are prefilled with, and limited to, either the range for local bills or the range for the currently selected archive file.
- The current bill is only changed if that bill is removed by a restore operation using "Delete Everything First".
- The meaning of "Delete Everything First" and "Overwrite Duplicate Items" was swapped, this has been corrected.

# 6.2.44

## Improved Archive restoration

The "Restore" button on the data management page has been split into two buttons. A "Select" button to allow an archive to be selected and a "Restore" button to actually perform the restore of the most recently selected archive. Once an archive is selected the display shows the range of dates it contains and the number of bills in that range. If you change the dates the count of bills will be adjusted accordingly and if you tap restore only the bills within that date range will be restored.

## Minor Improvements and bug fixes

A number of improvements have been made that would not normally be visible, including:
- Tighter security of licenses and subscriptions by checking their digital signature
- Improved messages in the "Slow Web Response" pop up

# 6.2.43

## Cloud Data Removal

This change adds a "Permanently Remove All My Cloud Data" button on the Data Management page. It is enabled by checking the "I understand this cannot be undone" check box. Once enabled, tapping it will remove any bills, bill images, lists of venues, or lists of people that have been saved to the cloud for you.

# 6.2.42

## Fix Minor Upload Bug

Occasionally the same image file was being uploaded twice. Because it's the same it did no harm but it did consume bandwidth unnecessarily so it has been corrected.

# 6.2.41

## Add Encryption Capability For Remote Data

You can now request that remote data be encrypted by adding a password in the cloud settings. This password is used to derive a key that is used to encrypt data before it is sent to the cloud and decrypt it after it is received from the cloud. If you forget your password you will still be able to read your remote data on the system where the password was entered, but forgotten passwords cannot be recovered.

If you change the password, subsequent bills (or images) sent to the cloud will be encrypted with the new password. Previously backed up bills will still be readable (they continue to use the old password but all the encryption keys you use are stored in order to permit recovery).

Your encryption keys are stored only on your device but can be archived and restored if you wish. If you uninstall DivisiBill, or lose access to your device you will lose access to any bills encrypted with a key derived from any password you do not remember. 

# 6.2.40

## Check Licenses Should Ignore "Only on WiFi"

The license check would not be attempted if "Only on WiFi" was set and WiFi was not available. This has been corrected, the license check is done as long as there is any Internet connection, even just a metered phone one.

## Improve Evaluation of Backup Options

If "Allow Cloud Backup" is off the rest of the cloud options are ignored and if "Only With WiFi" is turned on, then "Images only With WiFi" is turned on as well.

# 6.2.39

## Add Local Bills to Remote List

Bills that were stored both locally and remotely were not being added to the remote list so if the user chose to hide local meals and show remote ones the bills that were both local and remote did not show up, this has been corrected.

## Download Required Remote Image When Opening a Remote Bill

If a remote bill is made the current one and it has only a remotely stored image both the bill and the image will be downloaded.

# 6.2.38

## Option to Upload Images with Bills

A new option on the "Settings" page allows bill images to be uploaded to the cloud along with bills. This is off by default because it can use a lot of bandwidth and storage.
When this option is on, any bill that has an image and is uploaded to the cloud will have its image uploaded as well. If a bill is downloaded from the cloud and it has an image stored in the cloud that image will be downloaded along with the bill.

Images are typically much larger than bills (a few hundred kB vs. a few kB) so there is an option to only upload images when WiFi is available. Actual costs vary, but as an example uploading using the Google Fi phone network costs $10 per GB, so you could typically upload hundreds of bills for a penny but only a few images.

## Only Scroll to The Current Bill if it has Changed

After selecting a different current bill, a bill list will scroll to keep the current bill in view. The scrolling used to be done always.

## Improve Venue Edit Page

The app displays a message showing a count of bills using the venue only if the venue name has been changed.

## Update Bill List When Location Changes

When the app location changes by a significant amount (more than 20m currently) the distances to venues reported in the bill list are updated. This was being done in the list sorted by distance, but not otherwise, that has been corrected and now all bill lists are updated, regardless of how they are sorted.

# 6.2.37

## Show Release Notes at Startup

If this is the first use of a new version of DivisiBill the release notes page will be shown after startup instead of the items page.

# 6.2.36

## Show Full Page

DivisiBill once again covers the entire page, including the device status bar at the top of the page. You can swipe down from the top margin to see the device status bar temporarily.

## Enhanced Archive Files

All bill archives are now created within zip compressed containers which typically reduces their size by a factor of 10.

There's now an option on the "Manage Data" page to allow bill images to be archived along with bills.

Archive restore from a zip container will now restore the first XML file and search the container for JPG images of any bills restored from that XML file.

## Show a "Current" Icon in Venue List

The venue for the current bill is now indicated by an icon in a venue list.

## Make properties Shell Selection Navigable

The "Properties" selection now allows use of the hamburger menu to navigate away from it. The Properties page shown by tapping the venue name on the "Items" or "Totals" pages returns only to those pages, as before.

## Always Allow Appropriate Page Navigation

Occasionally, the hamburger icon would be hidden when it should be present. This has been corrected so that the hamburger icon is always shown when it is appropriate to navigate to another page.

# 6.2.35

## Update Meal Group Venue Location When It Changes

If a venue location was updated and meals grouped by venue were being shown the location shown with the venue would not be updated, it is now.

## Correct 'Save' Action on Properties Page

Previously tapping the 'Save' icon was not correctly saving any image file associated with the bill, or entering the newly saved bill into the bill list. These errors have been corrected.

# 6.2.34

## Double Tap To Edit Venue

In a bill list that is grouped by venue, double tapping on a venue name will open the venue edit page for that venue.

# 6.2.33

## Add confirmation for renaming in-use venues

You are prompted for confirmation before renaming a venue that is currently in use.

## Reorder Affected Lists When a Venue Location Changes

When a venue location changes, the list of bills by distance was not being updated; this has been corrected.
    
## Always Allow Diner Undelete

Rarely, a stored bill would have non-contiguous DinerIDs, for example 1 and 6. In this case, the dinerID would be shown on the assignment button, which was unnecessary and confusing. If deleted, the diner could not be undeleted. These problems have been corrected.

# 6.2.32
    
## Make Current Bill Visible

When you navigate to a list of bills we scroll the current bill into view (or the current venue if bills are grouped by venue).

## Allow Bill Groups to be Deselected

Tapping a selected bill in the center already deselected it, the same action now works when bills are grouped by venue. 

## Add a "Scroll to Current" Bill Command

The bill list pages now have a command to scroll the current bill into view (or the current venue if bills are grouped by venue).

# 6.2.31
    
## Improve meal List User Interface Responsiveness

You can tap in the center of a bill list item to select or deselect it but for the past couple of releases that tap would be mistaken for a swipe initiation. This no longer happens, swipe actions may only be initiated from right or left of center.

# 6.2.30

## Indicate the Current Meal

The bill list now shows an icon to denote the current bill.

## Enhance meal selection Button logic

On Android tapping in the center of a different meal list item would just clear the current selection. This has been corrected and now also selects the new bill.

## Use Explicit Scaling in Scroll Buttons

The scroll button size change when tapped is now more obvious.

# 6.2.29

## Use Consistent Scroll Buttons

Any list that could get longer than a single page (items, bills, people, venues, people lists and venue lists) is scrollable and has indicators (an up or down arrow in a circle) showing the direction in which there are unseen elements. The indicators also act as buttons and can be tapped or long pressed to scroll up or down a page or move to the ends of the list.

These buttons used to be different on some lists, now they look and work identically across all lists and provide visual feedback when used.

# 6.2.28

## Show a Few Bills Per Group

When grouping bills by venue on a bill list page only the first few bills for each venue are shown.

To see all the bills for a venue you can tap to expand the venue heading to see the most recent bills. If there are too many to show conveniently there will be an "all bills" button at the end of the short list that you can tap to open a new page containing all the bills for that venue in creation order (newest first).

## Improved Bill List Layout

The individual entries in a bill list are laid out slightly more neatly, especially when the list is grouped by venue name so there is no venue name on individual entries.

# 6.2.27

## Improve Scrolling Bill List

When scrolling the list of bills using the scroll buttons they are hidden and no scrolling animation is used. When the scroll completes the appropriate button or buttons reappear. Scrolling to the beginning or end of the list using a long press on one of the buttons is now much quicker. Scrolling using swipe up or down is unchanged.

The scroll buttons themselves are larger and surrounded by a semi-transparent area.

# 6.2.26

## Redefine Distances that are 'Close'

When showing distances smaller ones are simply shown as 'close'. The threshold for 'close' was 100m, now it is 10m because GPS can be quite accurate and manual entry even more so.

## Allow Long press to Scroll to Beginning/End

A long press to scroll to the beginning or end of a list was already allowed on the Bill list pages, now it is allowed for the people list and venue list too.

## Ask Before Creating a Venue

If you double tap the venue name on a bill properties page it takes you to the venue definition. The application used to create a venue record of there wasn't one, now it asks first and if it does create one for the venue it has no default location.

## Show Meal List Download Icons

When cloud access was turned on as a result of a request to show remote bills the remote/local status icons on each bill were not shown. This has been corrected.

# 6.2.25

## Change Scroll to Start/End of Bill List

Because a double tap did not work wall, scrolling to the start or end of the list is now triggered by a long press of the scroll buttons.

## Scroll to Moved Meal Group

When a meal group is moved (because it is in a list sorted by date and the meal with that date is deleted or a newer one added) the list will scroll to the new location so as to keep the group in view.

## Collapse Bill Group When Another is Selected

When you are viewing a list of bills grouped together by venue and you click to expand a group the currently expanded group will be collapsed automatically

## Change Sharing now includes even Sharing

On the items page you may change the current sharing of an item by tapping in the left margin or by selecting the item, using the menu for the page and selecting 'Change'. It used to alternate between no sharing and sharing proportionally, now it includes sharing equally as well.


## Go to Page after restore completion

The notification for restore completion is replaced with automatic navigation to the Bill List by Age Page.

## Count Deleted Bills Correctly

If multiple bills are selected for deletion but one of them is the current bill it will not be deleted. It was incorrectly being counted as having been deleted.

# 6.2.24

## Improvements to Handling Lists of Bills

When 'Show Venues' is selected on a list of bills, the list changes to a list of Venues. Tap on a venue to see a list of bills for that venue.

## Allow Scroll to Beginning or End of Bill List

The Scroll Up/Down buttons on the list of bills now accept a double tap to scroll to the beginning or end of the list respectively.

## Handle Empty Venue Name in Stored Bills

Some older versions of DivisiBill could create bills with no stored venue name, These now show up as "Unknown Venue".

# 6.2.23

## Warn The user if No Bills are to Be Archived

An attempt to archive with no bills selected now produces an error message rather than just creating an archive with no bills in it.

# 6.2.22

## Check for Image File Presence

When restoring a bill from an archive or downloading it from the cloud the application now checks for the presence of an image or a deleted image.

## Always Send user Feedback

User initiated feedback is sent regardless of telemetry settings since the intent is clear.

##  Handle Retrying Web Service Call

After a web service call failed but a retry succeeded the app would behave as if the call had failed. This has been corrected.

## Archive Selected Bills

It is now possible to select a set of bills on a "Bill List" page and then go to the "Manage Data" page and request that only the selected bills be archived.

# 6.2.21

## Restoring an Archive Checks Remote

Restoring an archive now checks whether restored bills are backed up to the cloud and either marks them as being available remotely or initiates a backup of those which are not.

## Correct Remote Bill Access

Bills stored in the cloud were inaccessible in 6.2.20, this has been corrected.

# 6.2.20

## Slow Web Service Calls

A progress bar has been added to the popup used to report slow web service calls. The progress bar shows how much time remains before abandoning the current request and trying again. 

An intermittent problem where the timeout on a call was ignored has been corrected.

## Improve People List Help

The image truncation was confusing - it has been made more obvious that the image is truncated.

# 6.2.19

## Improved UI on Settings and Properties

Most occurrences of a switch have been replaced by a checkbox and some minor reformatting has been done on the Settings and Properties pages.

# 6.2.18

## Change Cloud Timeout to 30s

If the web service is not responsive the app waits 30s before giving up instead of waiting 100s as it did before.

## Counting Improvements

The dialog that pops up when waiting for a result or to retry a call to a a web service has a countdown to retry and a count of seconds since the last try. With this change the visible count is not updated when the app is in the background (although the timer remains active and will resume at the correct time). Timing accuracy has also been improved. 

# 6.2.17

## Enhance Archiving with Explicit Related Item Filtering

A new "Only Related People and Venues" checkbox is added to the data management page. It allows you to limit archived or restored people and venues to just those relating to the bills to be archived or restored.

## Enhance app lifecycle handling and web service retry logic

If you switch away from the app while it is trying to connect to the web service it will now pause the connection attempt and resume it when you return to the app. If the connection attempt fails it will retry it after a short delay.

## Improve Format of "Telemetry" Popup

During initialization DivisiBill may ask the user whether they wish to send telemetry in the event of a failure. The appearance of this dialog has been improved.

# 6.2.16

## Initial Popup For license Check

When DivisiBill starts it checks a web service for licensing, if this check did not quickly succeed it would display a series of questions. Now it shows a popup while it retries errors and/or waits for responses. the popup closes automatically if a good response is received or you elect to continue without waiting for licenses.

# 6.2.15

## Correct OCR License Purchase Message

When purchasing additional scans the message showed an incorrect number remaining, this has been corrected.

## Remove Extra message Buying a Subscription

Purchasing a subscription showed two messages after switching back from the "purchase a subscription" UI. Now only one is shown.

## Update OCR Scan Messages for Clarity

Replaced "OCR license" with "scan" in user alerts to better reflect the functionality for consistency and clarity.

# 6.2.14

## Change Licensing Help to a Hyperlinked Text

The Settings page now has text to tap to open up the help text licensing page and the licensing user interface has been simplified.

## Reference to Default Coupon After Tax

The Settings page was referring to the Coupon After Tax setting for the current bill rather than the default value for all new bills. this has been corrected.

# 6.2.13

## Add Licensing Help Button

The Settings page now has a button to open up the help text licensing page so you can get more information on licensing before purchasing a license or subscription.

# 6.2.12

## Camera Availability Checks

The app now explicitly handles the case where no camera is present (or where the camera permission has been denied by the user).

# 6.2.11

## Implement Scroll Up/Down Indicator Buttons for Long Lists

Wherever a list is longer than a page an indicator button shows at the top and/or bottom of the visible items to indicate that there are more items off-screen in that direction. Either scroll the list or click the button to see more items. This applies to all but the totals list (which is too short to need it). 

## Clarify 'Continue' Choice

Make it clear that if there's a problem accessing the web service the 'continue' option always means 'continue without a license'.

# 6.2.10

## Load Rounded Amount in Existing Bill

The Rounded Amount for a newly loaded bill could show up a zero instead of its actual value. This also distorted calculations of the payment amount. This has been corrected.

# 6.2.9

## Increase the Data Entry Wait Time

DivisiBill waits for the user to stop providing input during data entry before attempting to format the text (if it is a number) or update other items based on what's entered. This happens on the properties, items and settings pages.  This delay has been increased, it is possible to signal 'done' immediately by pressing the 'enter' key (which may be labeled 'done' or simply have a symbol on it) if you do not wish to wait.

# 6.2.8

## Handle Tip Delta Correctly

A tip delta is used generally because you want a specific tip amount and it's not an exact 1/4 percent multiple of the bill subtotal. If one was in use Divisibill did not correctly divide it among participants and reported an error "Oops, rounding error...". This has been corrected.

## Rounded Amount = $0 in Error

Occasionally a change to the rounded amount was not noticed and it showed as $0, this has been corrected.

## Give a Newly Created Venue a Location

A newly created venue now gets the current location by default. The location can be cleared by double tapping on it, or changed by single tapping.

## Allow OCR After Camera

If you went directly to the camera page to take a picture of a bill to create an image the OCR button on the image page did not work. This has been corrected by ensuring that the OCR button also saves the current image if necessary.

## Improve Properties Page User Interface

The font size has been increased slightly and when an entry field is selected it is enlarged further to make data entry easier.

If you press enter after typing a value on an on-screen-keyboard the keyboard will be dismissed and focus will be removed from the field.

The Tip Delta amount is the difference between the calculated tip percentage and the actual tip amount. It is now recalculated along with the tip rate whenever the tip amount is changed, and zeroed when the tip rate is changed. It is shown with a 'non default' notation if it is set.

# 6.2.7

## Improved Handling of Long Lists of Items

Lists longer than a page now show up/down buttons to notify off-screen items and allow easy scrolling to them.

## Item Count on Bill Summaries

Each bill summary now includes an item count.

## Delete Correct Image

When deleting a bill the image for the current bill was being deleted instead of the image corresponding to the bill being deleted. This has been corrected.

## Help Updated

The help files have been updated to be consistent with version 6.2.7.

# 6.2.6

## Allow Multiple Bill Deletion on Dummy Bills

A brand new install creates dummy bills and because they were not stored locally the multi-bill select did not delete them. This has been corrected.

## Retain Current Image During Undelete

An undelete image operation on a bill with a current image as well as a deleted one just swaps the two images, so that a second undelete puts back the original one. Note that an image you just selected or created on the image page does not count as a new one until you exit the page.

## Always Permit Item Add While Filtering

The app would fault if you attempted to add an item while the selected item was not visible because it was filtered out.

# 6.2.5

## Show a 'Has Image' Indication in Bill List

Lists of bills now include an indication whether or not each bill has a stored image associated with it. If the bill has a stored image ten at the end of each entry (by the cloud/local icons) is a new icon.

## Undelete Image Permitted

The details page shown when you double tap a bill in the list now shows whether a bill has a recoverable image. If such a bill is selected the Image page now permits its deleted image to be recovered by using the "Undelete" menu selection (or using the Undelete button shown if there is no current image).

## Deleting an Image Creates a New Bill

Deleting an image from an old bill should have created a new one but instead it was simply deleting the image from the existing bill. This has been corrected and a new bill is now created rather than modifying the existing one.

# 6.2.4

## Speed Up Initial Bill Evaluation

In parallel with initialization the app evaluates whether each local bill is stored in the cloud in order to show this status. To do this it downloads names for all the cloud bills. It used to do this 100 at a time, now it does 1000 at a time which can be considerably faster (1s vs. 6s for 3000 bills in testing, likely faster in production depending on your Internet speed).

Once the evaluation described above completes (typically in a few seconds), the status of individual bills is accurately displayed.

## Hide Cloud/Local Icons in Bill List

The local/remote icons in the bill list are not useful if cloud access is not available, so we hide them in that case. For example, when the user does not permit cloud access or cloud access is not available.

## Improved Download

When downloading bills completes the message displayed now shows the number of downloads that succeeded and/or failed.

Canceling a download is now more reliable.

Rather than showing a busy indicator for the whole page during bill download we show one for each bill until it is downloaded.

## Improved Bill Deletion

If deleting multiple bills takes significant time or if some of the deletions fail (perhaps because the process was canceled) a status message is shown.

When deleting a single bill, if it is the selected bill then we select an alternate (ideally the next bill in the list).

## Improved Undelete

When undeleting bills into a list sorted by name or distance the undeleted bill could be inserted in the wrong place in the list.

When undeleting venues into a list sorted by distance the undeleted venue could be inserted in the wrong place in the list.

These problems have been corrected.

# 6.2.3

## Notify User if Archive to Disk Fails

Previously it would fail silently, now it displays a message.

## Do Not Wait After Reporting Pro License

When a pro license is discovered where previously there had been none a message is displayed. We no longer wait solely for the user to acknowledge that message before continuing, it disappears on its own after a few seconds. 

## Upgrade to .NET 9

The build and various dependent libraries are upgraded to .NET 9. This should make no functional difference except that a few actions will be faster.

# 6.2.2

Experimental upgrade to .NET 9. No user visible changes.

# 6.2.1

## Add an Option to Show Web Service Information

The "About" page (a tab on the "Information and Problems" page) now has a "Show Web Service Information" checkbox.

If checked it shows the base URL used to reach the web service and details about the service itself if they are available.

## Add Swipe Menu Choices to Items Page

Swipe up and down through a long list of items is unreliable so this introduces command menu alternatives.

# 6.2.0

## First Open Source Release

Prior to this release (November 2024) the DivisiBill sources were private, this moves them into open source on GitHub [here](https://github.com/david-maw/DivisiBill). To build the released code you need to define a variety of secrets but the app runs without them. Without the defined secrets OCR and cloud storage are not available but all other features work.

