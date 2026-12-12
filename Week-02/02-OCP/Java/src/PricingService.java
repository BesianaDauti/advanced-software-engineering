public class PricingService {
    public int price(String plan, int fee) {
        if ("STUDENT".equals(plan)) {
            return (int) (fee * 90L / 100);
        }
        if ("PROFESSOR".equals(plan)) {
            return (int) (fee * 80L / 100);
        }
        if ("ALUMNI".equals(plan)) {
            return (int) (fee * 85L / 100);
        }
        return fee;
    }
}
