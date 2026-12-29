import { DotNetObject, ScrollValues } from "./common";
import { ScrollOrientation } from "./enums";
import { TextField } from "./input/text-field";
import { PullToRefreshBox } from "./layout/pull-to-refresh-box";
import { ScrollBox } from "./layout/scroll-box";
import { HorizontalPager } from "./layout/horizontal-pager";
import { BottomSheet } from "./modals/bottom-sheet";
import { AdaptiveNavigationLayoutObserver } from "./navigation/adaptive-navigation";
import { createNavigationLedger as createLedger } from "./navigation/navigation-ledger";
import { NavigationLedgerBackend } from "./navigation/navigation-ledger-contract";
import { CloseRequestWatcher } from "./modals/close-watcher";
import { AccessibleButton } from "./controls/accessible-button";

export function createAccessibleButton(element: HTMLElement): AccessibleButton {
    return new AccessibleButton(element);
}

export function createNavigationLedger(
    dotNetObject: DotNetObject
): NavigationLedgerBackend {
    return createLedger(dotNetObject);
}

export function createCloseRequestWatcher(
    dotNetObject: DotNetObject
): CloseRequestWatcher {
    return new CloseRequestWatcher(dotNetObject);
}

export function createScrollBox(
    element: HTMLElement,
    dotNetObject: DotNetObject,
    throttleMs: number,
    orientation: ScrollOrientation
): ScrollBox {
    return new ScrollBox(element, dotNetObject, throttleMs, orientation);
}

export function createPullToRefreshBox(
    contentElement: HTMLElement,
    dotNetObject: DotNetObject,
): PullToRefreshBox {
    return new PullToRefreshBox(contentElement, dotNetObject);
}

export function createBottomSheet(
    contentArea: HTMLElement,
    dotNetObject: DotNetObject
): BottomSheet {
    return new BottomSheet(contentArea, dotNetObject);
}

export function createHorizontalPager(
    element: HTMLElement,
    dotNetObject: DotNetObject
): HorizontalPager {
    return new HorizontalPager(element, dotNetObject);
}

export function createTextField(
    element: HTMLTextAreaElement,
    maxLines: number,
    minLines: number,
    dotNetObject: DotNetObject,
    initialValue: string,
    enterBehavior: string,
    enterModifier: string,
    virtualEnterBehavior: string,
    canSubmit: boolean
): TextField {
    return new TextField(
        element,
        maxLines,
        minLines,
        dotNetObject,
        initialValue,
        enterBehavior,
        enterModifier,
        virtualEnterBehavior,
        canSubmit
    );
}

export function createAdaptiveNavigationLayoutObserver(
    element: HTMLElement,
    dotNetObject: DotNetObject
): AdaptiveNavigationLayoutObserver {
    return new AdaptiveNavigationLayoutObserver(element, dotNetObject);
}

export function showDialog(dialog: HTMLDialogElement) {
    dialog.showModal();
}

export function closeDialog(dialog: HTMLDialogElement) {
    dialog.close();
}

// Native dismissal (Escape or a click outside) bypasses the dropdown's click handlers.
export function createPopoverObserver(popover: HTMLElement, dotNetObject: DotNetObject) {
    const onToggle = () => {
        void dotNetObject.invokeMethodAsync("OnPopoverToggled", popover.matches(":popover-open"));
    };
    popover.addEventListener("toggle", onToggle);
    return { dispose: () => popover.removeEventListener("toggle", onToggle) };
}

export function showPopover(popover: HTMLElement) {
    popover.showPopover();
}

export function hidePopover(popover: HTMLElement) {
    popover.hidePopover();
}

export function isNearBottom(element: HTMLElement, threshold: number): boolean {
    if (!element) return false;

    const distanceToBottom = element.scrollHeight - (element.scrollTop + element.clientHeight);
    return distanceToBottom < threshold;
}

export function scrollToBottom(element: HTMLElement): void {
    if (!element) return;
    element.scrollTop = element.scrollHeight;
}

export function scrollToTop(element: HTMLElement): void {
    if (!element) return;
    element.scrollTop = 0;
}

export function scrollToPosition(element: HTMLElement, position: number, isVertical: boolean) {
    if (!element) return;
    if (isVertical) {
        element.scrollTop = position;
    } else {
        element.scrollLeft = position;
    }
}

export function getScrollValues(element: HTMLElement): ScrollValues {
    if (!element) return {
        scrollTop: 0,
        scrollLeft: 0,
        scrollHeight: 0,
        scrollWidth: 0,
        clientHeight: 0,
        clientWidth: 0
    };
    return {
        scrollTop: element.scrollTop,
        scrollLeft: element.scrollLeft,
        scrollHeight: element.scrollHeight,
        scrollWidth: element.scrollWidth,
        clientHeight: element.clientHeight,
        clientWidth: element.clientWidth
    };
}
