(() => {
    "use strict";

    function initializeCollectionSelector() {
        const selector = document.getElementById("collection-selector");

        if (!selector) {
            return;
        }

        const tabs = Array.from(
            selector.querySelectorAll("[data-collection-target]")
        );

        const panels = Array.from(
            document.querySelectorAll("[data-collection-panel]")
        );

        if (tabs.length === 0 || panels.length === 0) {
            return;
        }

        const activateCollection = (collectionName, focusTab = false) => {
            const selectedTab = tabs.find(
                tab => tab.dataset.collectionTarget === collectionName
            );

            const selectedPanel = panels.find(
                panel => panel.dataset.collectionPanel === collectionName
            );

            if (!selectedTab || !selectedPanel) {
                return;
            }

            tabs.forEach(tab => {
                const isSelected = tab === selectedTab;
                tab.classList.toggle("active", isSelected);
                tab.setAttribute("aria-selected", String(isSelected));
                tab.tabIndex = isSelected ? 0 : -1;
            });

            panels.forEach(panel => {
                const isSelected = panel === selectedPanel;
                panel.hidden = !isSelected;
                panel.classList.toggle("active", isSelected);
            });

            if (focusTab) {
                selectedTab.focus();
            }
        };

        tabs.forEach((tab, index) => {
            tab.addEventListener("click", () => {
                activateCollection(tab.dataset.collectionTarget);
            });

            tab.addEventListener("keydown", event => {
                if (!["ArrowDown", "ArrowUp", "Home", "End"].includes(event.key)) {
                    return;
                }

                event.preventDefault();

                let targetIndex = index;

                if (event.key === "ArrowDown") {
                    targetIndex = (index + 1) % tabs.length;
                } else if (event.key === "ArrowUp") {
                    targetIndex = (index - 1 + tabs.length) % tabs.length;
                } else if (event.key === "Home") {
                    targetIndex = 0;
                } else if (event.key === "End") {
                    targetIndex = tabs.length - 1;
                }

                activateCollection(
                    tabs[targetIndex].dataset.collectionTarget,
                    true
                );
            });
        });

        const initialTab =
            tabs.find(tab => tab.getAttribute("aria-selected") === "true") ??
            tabs[0];

        activateCollection(initialTab.dataset.collectionTarget);
    }

    function initializeSobrePage() {
        initializeCollectionSelector();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeSobrePage);
    } else {
        initializeSobrePage();
    }

})();
