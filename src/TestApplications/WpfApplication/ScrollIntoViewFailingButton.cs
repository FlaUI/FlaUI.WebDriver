using System.Runtime.InteropServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;

namespace WpfApplication
{
    public enum ScrollIntoViewFailure
    {
        Fail,
        InvalidArgument,
    }

    /// <summary>
    /// A button that exposes the ScrollItem pattern but fails ScrollIntoView, as Flutter (E_FAIL) and
    /// Eclipse SWT (E_INVALIDARG) applications do.
    /// </summary>
    public class ScrollIntoViewFailingButton : Button
    {
        private const int HResultFail = unchecked((int)0x80004005);
        private const int HResultInvalidArgument = unchecked((int)0x80070057);

        public ScrollIntoViewFailure Failure { get; set; }

        protected override AutomationPeer OnCreateAutomationPeer() => new ScrollIntoViewFailingButtonAutomationPeer(this);

        private sealed class ScrollIntoViewFailingButtonAutomationPeer : ButtonAutomationPeer, IScrollItemProvider
        {
            private readonly ScrollIntoViewFailingButton _owner;

            public ScrollIntoViewFailingButtonAutomationPeer(ScrollIntoViewFailingButton owner) : base(owner)
            {
                _owner = owner;
            }

            public override object GetPattern(PatternInterface patternInterface) =>
                patternInterface == PatternInterface.ScrollItem ? this : base.GetPattern(patternInterface);

            public void ScrollIntoView()
            {
                var hresult = _owner.Failure == ScrollIntoViewFailure.Fail ? HResultFail : HResultInvalidArgument;
                throw new COMException("ScrollIntoView is not supported by this element", hresult);
            }
        }
    }
}
