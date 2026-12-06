using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // La boutique du marchand
    public class ShopMenu : MenuPanel
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text goldText;
        [Tooltip("« Acheter » / « Vendre » (Q / E pour changer)")]
        [SerializeField] private TMP_Text modeText;
        [SerializeField] private TMP_Text emptyText;
        [SerializeField] private Transform listContainer;
        [SerializeField] private ItemRowButton rowPrefab;

        [Header("Fiche de l'article")]
        [SerializeField] private Image detailIcon;
        [SerializeField] private TMP_Text detailName;
        [SerializeField] private TMP_Text detailDescription;
        [SerializeField] private TMP_Text detailOwned;

        [SerializeField] private NotificationToast toast;

        private IShop shop;
        private bool selling;
        private readonly List<KeyValuePair<ItemRowButton, IShopOffer>> rows = new List<KeyValuePair<ItemRowButton, IShopOffer>>();

        public void Show(IShop merchant)
        {
            if (shop != null) shop.OnChanged -= Refresh;
            shop = merchant;
            shop.OnChanged += Refresh;
            if (titleText != null) titleText.text = shop.MerchantName;
            selling = false;
            Build();
            Open();
        }

        // Q / E : acheter ou vendre
        protected override void Update()
        {
            base.Update();
            if (!IsOpen || !IsTopmost || shop == null) return;
            if (UIInput.PreviousTabPressed || UIInput.NextTabPressed)
            {
                selling = !selling;
                Build();
                if (firstSelected != null) firstSelected.Select();
            }
        }

        private IReadOnlyList<IShopOffer> CurrentOffers
        {
            get
            {
                if (selling)
                {
                    return shop.SellOffers;
                }
                else
                {
                    return shop.Offers;
                }
            }
        }

        protected override void HandleClosing()
        {
            if (shop != null) shop.OnChanged -= Refresh;
            shop = null;
        }

        private void Build()
        {
            UINavigation.ClearChildren(listContainer);
            rows.Clear();
            var selectables = new List<Selectable>();
            var offers = CurrentOffers;
            foreach (var offer in offers)
            {
                var row = Instantiate(rowPrefab, listContainer);
                row.Setup(offer.Item);
                var o = offer;
                row.OnChosen += _ => { if (selling) TrySell(o); else TryBuy(o); };
                row.OnHighlighted += _ => ShowDetail(o);
                rows.Add(new KeyValuePair<ItemRowButton, IShopOffer>(row, offer));
                selectables.Add(row.Button);
            }
            UINavigation.Vertical(selectables);
            if (selectables.Count > 0)
            {
                firstSelected = selectables[0];
            }
            else
            {
                firstSelected = null;
            }
            if (modeText != null) {
                if (selling)
                {
                    modeText.text = "VENDRE (moitié prix)";
                }
                else
                {
                    modeText.text = "ACHETER";
                }
            }
            if (emptyText != null)
            {
                emptyText.gameObject.SetActive(offers.Count == 0);
                if (selling)
                {
                    emptyText.text = "Rien à vendre.";
                }
                else
                {
                    emptyText.text = "Plus rien en stock.";
                }
            }
            Refresh();
            if (offers.Count > 0) ShowDetail(offers[0]);
            else ClearDetail();
        }

        private void ClearDetail()
        {
            if (detailIcon != null) detailIcon.enabled = false;
            if (detailName != null) detailName.text = "";
            if (detailDescription != null) detailDescription.text = "";
            if (detailOwned != null) detailOwned.text = "";
        }

        private void Refresh()
        {
            if (shop == null) return;
            if (goldText != null) goldText.text = $"Or : {shop.Gold}";
            foreach (var r in rows) r.Key.SetRightText($"{r.Value.Price} or");
        }

        private void ShowDetail(IShopOffer offer)
        {
            if (offer == null) return;
            if (detailIcon != null)
            {
                detailIcon.sprite = offer.Item.Icon;
                detailIcon.enabled = offer.Item.Icon != null;
                detailIcon.preserveAspect = true;
            }
            if (detailName != null) detailName.text = offer.Item.Name;
            if (detailDescription != null) detailDescription.text = offer.Item.Description;
            if (detailOwned != null) detailOwned.text = $"Vous en avez : {offer.Owned}";
        }

        private void TryBuy(IShopOffer offer)
        {
            if (shop == null || offer == null) return;
            if (shop.Buy(offer))
            {
                if (toast != null) toast.Show($"{offer.Item.Name} acheté(e) (−{offer.Price} or)", offer.Item.Icon);
                ShowDetail(offer);
            }
            else if (toast != null) toast.Show("Pas assez d'or !", null);
        }

        // Vend un exemplaire ; la liste est refaite si le dernier est parti
        private void TrySell(IShopOffer offer)
        {
            if (shop == null || offer == null) return;
            if (!shop.Sell(offer)) return;
            if (toast != null) toast.Show($"{offer.Item.Name} vendu(e) (+{offer.Price} or)", offer.Item.Icon);
            Build();
            if (firstSelected != null) firstSelected.Select();
        }
    }
}
