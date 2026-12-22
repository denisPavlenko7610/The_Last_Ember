# Shared UI components

`DesignTokens.uss`, `Base.uss`, `Components.uss` and these UXML templates are game-owned primitives for screens authored
under `Assets/_Project/UI`. Every template root includes `ui-root` so semantic variables and typography apply when the
template is used independently.
The linked `RD.Menus` templates remain the source for the main menu and settings page; use these primitives for other
game-specific screens rather than copying the linked package.

| Template | Root name | State classes |
|---|---|---|
| `ButtonTemplate.uxml` | `button` | `ui-button--primary`, `ui-button--danger`, `ui-button--quiet` |
| `TabsTemplate.uxml` | `tabs` | container for `TabTemplate.uxml` instances |
| `TabTemplate.uxml` | `tab` | `ui-tab--selected`, `:hover`, `:focus`, `:active`, `:disabled` |
| `ListTemplate.uxml` | `list` | scrollable list container |
| `ListItemTemplate.uxml` | `list-item` | `ui-list-item--selected`, `:hover`, `:focus`, `:active`, `:disabled` |
| `ModalTemplate.uxml` | `modal` | `ui-modal--open`, `ui-modal--busy` |
| `StatusTemplate.uxml` | `status` | `ui-status--info`, `ui-status--success`, `ui-status--warning`, `ui-status--danger` |
| `ProgressTemplate.uxml` | `progress` | `ui-progress--complete`, `ui-progress--warning`, `ui-progress--danger`, `ui-progress--indeterminate` |
| `TooltipTemplate.uxml` | `tooltip` | `ui-tooltip--visible`, `ui-tooltip--above`, `ui-tooltip--below`, `ui-tooltip--left`, `ui-tooltip--right` |
| `ItemSlotTemplate.uxml` | `item-slot` | `ui-item-slot--empty`, `ui-item-slot--stacked`, `ui-item-slot--selected` |
| `ItemDetailTemplate.uxml` | `item-detail` | `ui-item-detail--empty` |

Declare the UXML assets with `<ui:Template>` and clone them where needed. Bind labels, callbacks and measured progress in
screen code; use `SetEnabled(false)` for unavailable actions and switch the state classes for selected/open/visible
states. The modal and tooltip are hidden by default. Keep modal navigation/focus restoration and tooltip triggering in
the owning screen; these assets provide presentation only. Progress fills use a percentage width supplied by the owner.

Use the same item-slot template for bag, hotbar and chest views. The screen owner binds its icon and quantity, and binds
the detail template from the selected entry; these templates contain no inventory, item-ID or container model and do not
duplicate state between screens. The detail owner supplies localized empty, name and description text from the current
item definition.

## Gameplay glyphs

`Glyphs.uss` maps the original monochrome SVGs in `Assets/_Project/UI/Icons` to semantic action, form and weather
classes. Use 40–48 px for actions and 24–32 px for HUD forms/weather; let the owning screen provide localized labels,
focus descriptions and the current input binding. Keep meaning in the silhouette and label, not hue alone. Inventory
item icons remain real-model renders and are covered separately by UI-021.