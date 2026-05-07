using System;
using System.Collections.Generic;
using System.Linq;
using RecipeBook.Interfaces;
using RecipeBook.Recipes;

namespace RecipeBook.Managers
{
    public class RecipeManager : ISearchable
    {
        public List<Recipe> AllRecipes { get; set; }
        public List<Recipe> FavoriteRecipes { get; set; }
        public List<Recipe> UserRecipes { get; set; }

        public RecipeManager()
        {
            AllRecipes = new List<Recipe>();
            FavoriteRecipes = new List<Recipe>();
            UserRecipes = new List<Recipe>();

            LoadSampleData();
        }

        //add
        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null) return;
            AllRecipes.Add(recipe);

            if (recipe is UserRecipe)
            {
                UserRecipes.Add(recipe);
            }
        }

        //delete
        public void DeleteRecipe(Recipe recipe)
        {
            if (recipe == null) return;
            AllRecipes.Remove(recipe);
            UserRecipes.Remove(recipe);
            FavoriteRecipes.Remove(recipe);
        }

        //search from interface
        public List<Recipe> SearchRecipes(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return AllRecipes;
            }

            query = query.ToLower();

            return AllRecipes
                .Where(r =>
                    r.Name.ToLower().Contains(query) ||
                    r.Country.ToLower().Contains(query) ||
                    r.Description.ToLower().Contains(query))
                .ToList();
        }

        //favorites
        public bool AddToFavorites(Recipe recipe)
        {
            if (FavoriteRecipes.Contains(recipe))
            {
                return false;
            }

            FavoriteRecipes.Add(recipe);
            return true;
        }

        public void RemoveFromFavorites(Recipe recipe)
        {
            FavoriteRecipes.Remove(recipe);
        }

        //filter
        public List<Recipe> FilterByCountry(string country)
        {
            return AllRecipes
                .Where(r => r.Country.ToLower() == country.ToLower())
                .ToList();
        }

        private void LoadSampleData()
        {
            // Sample data for testing
            AllRecipes.Add(new CountryRecipe
            {
                Name = "Spaghetti Carbonara",
                Country = "Italy",
                Description = "Classic Italian pasta made with eggs, cheese, guanciale, and black pepper. It is creamy without using cream.",
                Ingredients = new List<string>
                {
                   "Spaghetti","Guanciale or pancetta/bacon", "Eggs","Egg yolks","Parmigiano Reggiano or parmesan",
                    "Black pepper","Pasta cooking water", "Salt", "Garlic optional", "Parsley optional"
                },
                Steps = new List<string>
                {
                    "Cut the guanciale into small thick pieces.",
                    "Whisk eggs, egg yolks, cheese, and black pepper in a large bowl.",
                    "Cook the spaghetti in salted boiling water.",
                    "Save some pasta water before draining the pasta.",
                    "Cook the guanciale until golden and crispy.",
                    "Toss the hot pasta with the guanciale and its fat.",
                    "Move the pasta into the egg and cheese mixture.",
                    "Add some pasta water and mix quickly until the sauce becomes creamy.",
                    "Serve immediately with extra cheese, pepper, or parsley."
                },
                ImagePath = "carbonara.jpg",
                Region = "Lazio",
                CulturalBackground = "A traditional Roman pasta dish"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Chicken Momo",
                Country = "Nepal",
                Description = "Steamed Nepali dumplings filled with seasoned ground chicken and served with dipping sauce.",
                Ingredients = new List<string>
                {
                    "Ground chicken","Red onion","Scallions","Fresh cilantro","Garlic","Ginger","Turmeric powder", "Red chili powder",
                    "Garam masala","Ghee or cooking oil","Dumpling wrappers","Cabbage leaves or parchment paper","Dipping chutney"
                },
                Steps = new List<string>
                {
                    "Prepare or buy ground chicken.",
                    "Mix chicken with onion, scallions, cilantro, garlic, ginger, turmeric, chili powder, garam masala, ghee, and oil.",
                    "Place a spoonful of filling in the center of each wrapper.",
                    "Wet the edge of the wrapper with water.",
                    "Pinch and fold the wrapper into a dumpling shape.",
                    "Line the steamer with cabbage leaves or parchment paper.",
                    "Steam the momos for 12 to 15 minutes until cooked.",
                    "Serve hot with dipping chutney."
                },
                ImagePath = "chicken_momo.jpg",
                Region = "Kathmandu",
                CulturalBackground = "A popular Nepali dumpling dish often served with spicy dipping sauce"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Butter Chicken",
                Country = "India",
                Description = "A creamy Indian chicken curry made with marinated chicken, tomato sauce, butter, spices, and cream.",
                Ingredients = new List<string>
                {
                    "Boneless chicken","Lemon juice","Salt","Greek yogurt or hung curd","Ginger-garlic paste","Kashmiri red chili powder or paprika",
                    "Garam masala", "Turmeric powder","Cumin powder","Coriander powder","Kasuri methi","Butter", "Onion","Tomatoes or tomato puree",
                    "Cashews or heavy cream","Green chilies optional","Water","Oil"
                },
                Steps = new List<string>
                {
                    "Pat the chicken dry and cut it into pieces.",
                    "Marinate the chicken with lemon juice, salt, chili powder, yogurt, ginger-garlic paste, garam masala, turmeric, cumin, coriander, kasuri methi, and oil.",
                    "Let the chicken rest in the marinade.",
                    "Cook the marinated chicken until it is just done.",
                    "Sauté onions until lightly golden.",
                    "Blend tomatoes and cashews into a smooth puree.",
                    "Heat butter and cook ginger-garlic paste, chilies, and spices.",
                    "Add the tomato-cashew puree and simmer until the sauce thickens.",
                    "Add the cooked chicken into the sauce.",
                    "Simmer with water until the chicken becomes tender and the sauce develops flavor.",
                    "Add salt, sugar, kasuri methi, and cream if using.",
                    "Serve with rice, naan, roti, or paratha."
                },
                ImagePath = "butter_chicken.jpg",
                Region = "North India",
                CulturalBackground = "A popular Indian curry known for its creamy tomato-based sauce"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Doro Wat",
                Country = "Ethiopia",
                Description = "A spicy Ethiopian chicken stew made with berbere spice, onions, butter, and hard-boiled eggs.",
                Ingredients = new List<string>
                {
                    "Bone-in chicken thighs or chicken pieces","Garlic","Ginger","Vegetable oil","Red onions","Tomato paste","Berbere spice","Water",
                    "Niter kibbeh or ghee","Korarima or green cardamom","Black pepper","Nutmeg","Salt","Hard-boiled eggs","Injera or flatbread"
                },
                Steps = new List<string>
                {
                    "Blend or mix ginger, garlic, and oil into a paste.",
                    "Cook minced onions slowly until caramelized and fragrant.",
                    "Add the ginger-garlic paste and tomato paste, then sauté for a few minutes.",
                    "Add berbere spice and stir for about one minute.",
                    "Add water and simmer the sauce.",
                    "Stir in niter kibbeh or ghee, cardamom, black pepper, nutmeg, and salt.",
                    "Add the chicken, cover, and simmer on low heat until tender.",
                    "Add hard-boiled eggs and simmer for a few more minutes.",
                    "Adjust salt and add water if the sauce is too thick.",
                    "Serve with injera or flatbread."
                },
                ImagePath = "doro_wat.jpg",
                Region = "Ethiopia",
                CulturalBackground = "A traditional Ethiopian stew often served with injera"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Cheeseburger",
                Country = "USA",
                Description = "A classic American burger made with a seasoned beef patty, cheese, bun, and fresh toppings.",
                Ingredients = new List<string>
                {
                    "Ground beef or ground chuck","Crushed crackers or panko breadcrumbs","Worcestershire sauce","Egg","Milk","Salt","Garlic powder",
                    "Onion powder","Black pepper","Hamburger buns","Cheese","Lettuce","Tomato","Pickles","Onion","Ketchup, mustard, mayo, or burger sauce"
                },
                Steps = new List<string>
                {
                    "Mix ground beef with breadcrumbs, egg, Worcestershire sauce, milk, and seasonings.",
                    "Divide the mixture into burger patties.",
                    "Shape the patties slightly larger than the buns.",
                    "Press a small dent in the center of each thick patty.",
                    "Heat a grill or skillet over medium heat.",
                    "Cook the patties until browned and cooked through.",
                    "Add cheese near the end if using.",
                    "Place the patties on hamburger buns.",
                    "Add lettuce, tomato, pickles, onion, and sauce.",
                    "Serve with fries or onion rings."
                },
                ImagePath = "cheeseburger.jpg",
                Region = "United States",
                CulturalBackground = "A classic American fast food and cookout dish"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Ratatouille",
                Country = "France",
                Description = "Traditional French vegetable stew made with eggplant, bell peppers, tomatoes, white wine, and herbs.",
                Ingredients = new List<string>
                {
                    "Eggplant","Zucchini","Red, yellow, or orange bell peppers","Onion","Garlic","Dry white wine","Crushed tomatoes",
                    "Dried oregano","Fresh basil","Olive oil","Salt","Black pepper","Vegetable broth or water with white wine vinegar as an alcohol substitute"
                },
                Steps = new List<string>
                {
                    "Cut the eggplant and salt it if preferred to remove extra moisture and reduce oil absorption.",
                    "After draining the eggplant, pat it dry with paper towels to remove extra moisture and salt.",
                    "Prepare the zucchini, bell peppers, onion, and garlic.",
                    "Heat olive oil in a large pan or pot.",
                    "Cook the onion and garlic until softened and fragrant.",
                    "Add the eggplant, zucchini, and bell peppers and cook until the vegetables begin to soften.",
                    "Add dry white wine, or use vegetable broth or water with a small amount of white wine vinegar as a substitute.",
                    "Add crushed tomatoes and dried oregano.",
                    "Simmer the stew until the vegetables are tender and the flavors come together.",
                    "Add fresh basil near the end of cooking.",
                    "Season with salt and black pepper, then serve warm."
                },
                ImagePath = "ratatouille.jpg",
                Region = "Provence",
                CulturalBackground = "A traditional French vegetable dish from Provence that highlights fresh summer vegetables"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Borscht",
                Country = "Ukraine",
                Description = "Traditional Ukrainian beet soup made with beef broth, cabbage, potatoes, vegetables, garlic, and fresh dill.",
                Ingredients = new List<string>
                {
                    "Beef bones or beef broth","Cubed stew beef optional","Red beets","Green cabbage or red cabbage","Potatoes","Carrots","Onion","Tomato paste",
                    "White vinegar","Sugar or maple syrup","Fresh garlic","Fresh dill","Bay leaves","Salt","Black pepper","Sour cream for serving","Olive oil"
                },
                Steps = new List<string>
                {
                    "Prepare the cabbage first because it takes the longest to cook.",
                    "Bring beef broth to a boil with cabbage, bay leaves, and peppercorns.",
                    "Cook the cabbage for about 20 minutes.",
                    "While the cabbage cooks, chop the beets, potatoes, carrots, and onion.",
                    "Saute the onion and carrots in a little olive oil until translucent, about 5 minutes.",
                    "Add the beets and a little more oil, then cook for another 5 minutes to make the zazharka.",
                    "Transfer the sauteed vegetables to the soup pot.",
                    "Add potatoes, tomato paste, and salt.",
                    "Cover and cook for about 20 minutes, or until the vegetables are tender.",
                    "Season the borscht with white vinegar, fresh garlic, sugar, and black pepper.",
                    "Turn off the heat and let the soup stand covered for 10 minutes.",
                    "Add fresh dill near the end.",
                    "Serve warm with sour cream."
                },
                ImagePath = "borscht.jpg",
                Region = "Ukraine",
                CulturalBackground = "A traditional Ukrainian beet soup known for its deep red color, sweet and sour flavor, fresh dill, and sour cream topping"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Kung Pao Chicken",
                Country = "China",
                Description = "Spicy Chinese stir-fried chicken with bell peppers, cashews, garlic, ginger, dried chilies, and a flavorful soy-based sauce.",
                Ingredients = new List<string>
                {
                    "Boneless skinless chicken breast","Dried chili peppers","Soy sauce or gluten-free tamari","Rice vinegar or sherry vinegar","Cornstarch","Sugar",
                    "Toasted sesame oil","Canola oil","Red bell pepper","Green bell pepper","Cashews","Scallions","Fresh garlic","Fresh ginger"
                },
                Steps = new List<string>
                {
                    "Make the Kung Pao sauce by mixing soy sauce, vinegar, and sugar in a bowl.",
                    "Cut the boneless skinless chicken breast into even strips or pieces.",
                    "Coat the chicken lightly with cornstarch so the sauce can cling to it.",
                    "Heat oil in a large skillet or wok.",
                    "Cook the chicken until crispy and cooked through, then remove it from the pan.",
                    "Stir-fry the red and green bell peppers for a few minutes.",
                    "Add scallions, cashews, fresh ginger, fresh garlic, and dried chili peppers.",
                    "Stir-fry everything for 1 to 2 minutes until fragrant.",
                    "Add the Kung Pao sauce and cooked chicken back into the pan.",
                    "Stir everything together until the chicken is coated in sauce.",
                    "Serve hot with rice."
                },
                ImagePath = "kung_pao_chicken.jpg",
                Region = "Sichuan",
                CulturalBackground = "A popular Chinese stir-fry dish inspired by Sichuan flavors, usually known for its spicy sauce, chilies, and crunchy nuts"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Salmon Sushi Rolls",
                Country = "Japan",
                Description = "Japanese sushi rolls made with sushi rice, nori, wasabi, smoked salmon, cucumber, and avocado.",
                Ingredients = new List<string>
                {
                    "2 cups Japanese sushi rice","6 tablespoons rice wine vinegar","6 sheets nori","2 tablespoons wasabi paste",
                    "8 ounces smoked salmon, cut into long strips","1 cucumber, peeled and sliced","1 avocado, peeled, pitted, and sliced"
                },
                Steps = new List<string>
                {
                    "Soak the sushi rice for 4 hours.",
                    "Drain the rice and cook it in a rice cooker with 2 cups of water.",
                    "Keep the rice slightly dry because rice wine vinegar will be added later.",
                    "Immediately after the rice is cooked, mix in the rice wine vinegar.",
                    "Spread the rice on a plate and let it cool completely.",
                    "Place one sheet of nori on a bamboo mat.",
                    "Press a thin layer of cooled rice onto the nori, leaving at least a 1/2 inch edge uncovered at the top and bottom.",
                    "Dot some wasabi paste over the rice.",
                    "Arrange smoked salmon, cucumber, and avocado about 1 inch from the bottom edge of the nori.",
                    "Slightly wet the top edge of the nori.",
                    "Roll tightly from the bottom to the top edge using the bamboo mat.",
                    "Cut the salmon roll into 8 equal pieces.",
                    "Repeat the same steps for the remaining rolls and serve."
                },
                ImagePath = "sushi.jpg",
                Region = "Japan",
                CulturalBackground = "A Japanese sushi roll variation using seasoned rice, seaweed, salmon, cucumber, avocado, and wasabi"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Bibimbap",
                Country = "Korea",
                Description = "Korean rice bowl topped with marinated beef, vegetables, fried egg, seaweed, and spicy gochujang sauce.",
                Ingredients = new List<string>
                {
                    "100 g beef mince","Soy sauce","Sesame oil","Brown sugar","Minced garlic","Spinach","Bean sprouts","Shiitake mushrooms","Carrots",
                    "Fine sea salt","Steamed rice","Eggs","Cooking oil","Toasted seasoned seaweed","Gochujang","Water","Toasted sesame seeds","Vinegar"
                },
                Steps = new List<string>
                {
                    "Mix the beef mince with soy sauce, sesame oil, brown sugar, and minced garlic.",
                    "Marinate the beef for about 30 minutes while preparing the other ingredients.",
                    "Mix the bibimbap sauce by combining gochujang, sesame oil, sugar, water, toasted sesame seeds, vinegar, and minced garlic in a bowl.",
                    "Cook the marinated beef in a wok or skillet with a little oil over medium-high to high heat for 3 to 5 minutes, or until fully cooked.",
                    "Cook the spinach and bean sprouts separately until tender.",
                    "Rinse, peel, and julienne the carrots.",
                    "Cook the carrots in a little oil with salt for 2 to 3 minutes.",
                    "Clean and thinly slice the shiitake mushrooms.",
                    "Cook the mushrooms in a little oil with salt for 2 to 3 minutes, or until cooked.",
                    "Fry the eggs sunny-side up or to your preference.",
                    "Place steamed rice into a bowl.",
                    "Add the cooked beef, spinach, bean sprouts, carrots, mushrooms, shredded seaweed, bibimbap sauce, and fried egg on top of the rice.",
                    "Mix everything together before eating and enjoy."
                },
                ImagePath = "bibimbap.jpg",
                Region = "Korea",
                CulturalBackground = "A popular Korean mixed rice dish served with vegetables, meat, egg, seaweed, and spicy gochujang sauce"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Pad Thai",
                Country = "Thailand",
                Description = "Thai stir-fried rice noodles with shrimp, chicken, or tofu, eggs, bean sprouts, peanuts, lime, and a sweet-spicy sauce.",
                Ingredients = new List<string>
                {
                    "Flat rice noodles","Oil","Garlic","Shrimp, chicken, or extra-firm tofu","Eggs","Fresh bean sprouts","Red bell pepper","Green onions",
                    "Dry roasted peanuts","Limes","Fresh cilantro","Fish sauce","Low-sodium soy sauce","Light brown sugar","Rice vinegar or tamarind paste","Sriracha","Peanut butter optional"
                },
                Steps = new List<string>
                {
                    "Cook the rice noodles according to package instructions until just tender.",
                    "Rinse the noodles under cold water and set aside.",
                    "Make the Pad Thai sauce by mixing fish sauce, soy sauce, brown sugar, rice vinegar or tamarind paste, Sriracha, and peanut butter if using.",
                    "Heat oil in a wok or large pan over medium-high heat.",
                    "Add shrimp, chicken, or tofu with garlic and bell pepper.",
                    "Cook shrimp for 1 to 2 minutes on each side, or cook chicken for 3 to 4 minutes until just cooked through.",
                    "Push everything to the side of the pan.",
                    "Add a little more oil and scramble the beaten eggs into small pieces.",
                    "Add the noodles, sauce, bean sprouts, and peanuts to the pan.",
                    "Toss everything together until combined and heated through.",
                    "Top with green onions, extra peanuts, cilantro, and lime wedges.",
                    "Serve immediately."
                },
                ImagePath = "pad_thai.jpg",
                Region = "Thailand",
                CulturalBackground = "A popular Thai noodle dish known for its balance of sweet, sour, salty, and spicy flavors"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Chicken Adobo",
                Country = "Philippines",
                Description = "Filipino chicken dish marinated and simmered in soy sauce, vinegar, garlic, bay leaves, pepper, and brown sugar.",
                Ingredients = new List<string>
                {
                    "Boneless skinless chicken thigh fillets","Garlic","Soy sauce","White vinegar","Bay leaves","Oil","Brown onion",
                    "Water","Brown sugar","Whole black pepper or cracked pepper","Green onions or scallions","Rice for serving"
                },
                Steps = new List<string>
                {
                    "Combine chicken, minced garlic, soy sauce, white vinegar, and bay leaves in a bowl.",
                    "Marinate the chicken for at least 20 minutes or up to overnight.",
                    "Heat oil in a skillet over high heat.",
                    "Remove the chicken from the marinade and reserve the marinade.",
                    "Sear the chicken on both sides for about 1 minute per side until browned, but do not cook it all the way through.",
                    "Remove the chicken from the skillet and set aside.",
                    "Heat the remaining oil in the skillet.",
                    "Add garlic and onion and cook for about 1 to 2 minutes.",
                    "Add the reserved marinade, water, brown sugar, and black pepper.",
                    "Bring the sauce to a simmer, then reduce the heat and simmer for 5 minutes.",
                    "Add the chicken back to the skillet.",
                    "Simmer uncovered for 20 to 25 minutes, turning the chicken once during cooking.",
                    "Cook until the sauce reduces into a thick glaze.",
                    "Coat the chicken in the glaze.",
                    "Serve over rice and garnish with sliced green onions."
                },
                ImagePath = "chicken_adobo.jpg",
                Region = "Philippines",
                CulturalBackground = "One of the most well-known Filipino dishes, famous for its savory, tangy soy-vinegar sauce"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Tacos",
                Country = "Mexico",
                Description = "Beef tacos made with seasoned ground beef, crispy taco shells or tortillas, cheese, lettuce, tomatoes, onion, and sauces.",
                Ingredients = new List<string>
                {
                    "Crispy taco shells or soft tortillas","Oil","Garlic","Onion","Ground beef","Tomato paste","Water","Garlic powder","Onion powder",
                    "Dried oregano","Cumin powder","Paprika","Cayenne pepper optional","Salt","Black pepper","Shredded cheese","Lettuce","Tomatoes","Sour cream","Taco sauce optional"
                },
                Steps = new List<string>
                {
                    "Preheat the oven to 180C or 350F.",
                    "Heat oil in a large skillet over high heat.",
                    "Add garlic and onion and cook for about 2 minutes until golden.",
                    "Add the ground beef and cook for about 2 minutes, breaking it apart as it changes from red to brown.",
                    "Add garlic powder, onion powder, dried oregano, cumin, paprika, cayenne pepper, salt, and black pepper.",
                    "Cook for another 2 minutes until the beef is cooked through.",
                    "Add tomato paste and water.",
                    "Cook for about 1 minute until the water evaporates and the beef filling is juicy but not watery.",
                    "Place taco shells in a baking pan.",
                    "Fill the shells with taco meat and top with cheese.",
                    "Bake for 5 to 7 minutes until the cheese melts and the shells are crispy.",
                    "Serve hot with lettuce, tomatoes, onion, sour cream, taco sauce, and any extra toppings you like."
                },
                ImagePath = "tacos.jpg",
                Region = "Mexico",
                CulturalBackground = "A traditional Mexican-style street food often served with seasoned meat, tortillas or shells, fresh toppings, and sauces"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Paella",
                Country = "Spain",
                Description = "Spanish mixed paella made with rice, chicken, shrimp, mussels, calamari, vegetables, saffron, and broth.",
                Ingredients = new List<string>
                {
                    "Extra virgin olive oil","Onion","Bell pepper","Garlic","Roma tomatoes or tomato sauce","Bay leaf","Paprika","Saffron threads","Salt","Black pepper",
                    "White wine","Boneless skinless chicken thighs","Fresh parsley","Spanish rice","Chicken broth","Frozen peas","Shrimp or prawns","Mussels","Calamari rings","Lemons"
                },
                Steps = new List<string>
                {
                    "Add olive oil to a skillet or large pan over medium heat.",
                    "Add onion, bell pepper, and garlic, then cook until the onion is translucent.",
                    "Add chopped tomato, bay leaf, paprika, saffron, salt, and black pepper.",
                    "Stir and cook for about 5 minutes.",
                    "Add white wine and cook for about 10 minutes.",
                    "Taste and add more salt if needed.",
                    "Add chicken pieces, chopped parsley, and rice to the pan.",
                    "Cook for 1 minute.",
                    "Slowly pour the chicken broth around the pan.",
                    "Gently shake the pan to spread the rice into an even layer.",
                    "Do not stir the rice after this point so a crispy bottom crust can form.",
                    "Bring the mixture to a boil, then reduce the heat to medium-low.",
                    "Cook uncovered for about 15 to 18 minutes.",
                    "Nestle the shrimp, mussels, and calamari into the rice.",
                    "Sprinkle peas on top.",
                    "Continue cooking without stirring for about 5 more minutes, until most of the liquid is absorbed and the rice is nearly tender.",
                    "Remove the pan from heat and cover it with a lid or foil.",
                    "Place a kitchen towel over the lid and let the paella rest for 10 minutes.",
                    "Garnish with fresh parsley and lemon slices.",
                    "Serve warm."
                },
                ImagePath = "paella.jpg",
                Region = "Valencia",
                CulturalBackground = "A famous Spanish rice dish with many regional variations, often made with saffron, meat, seafood, vegetables, and a crispy rice crust called socarrat"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Falafel",
                Country = "Egypt",
                Description = "Crispy fried falafel made with soaked dried chickpeas, fresh herbs, onion, garlic, spices, baking powder, and sesame seeds.",
                Ingredients = new List<string>
                {
                    "Dried chickpeas","Baking soda optional","Fresh parsley","Fresh cilantro","Fresh dill","Onion","Fresh garlic cloves","Kosher salt","Black pepper",
                    "Cumin","Coriander","Cayenne pepper","Baking powder","Sesame seeds optional","Oil for frying","Extra virgin olive oil optional"
                },
                Steps = new List<string>
                {
                    "Soak the dried chickpeas in plenty of water for 24 hours.",
                    "Add a little baking soda to the soaking water if desired to help soften the chickpeas.",
                    "Drain the chickpeas very well after soaking.",
                    "Add chickpeas, parsley, cilantro, dill, garlic, onion, cumin, coriander, cayenne pepper, salt, and black pepper to a food processor.",
                    "Pulse a little at a time until the mixture is finely ground and has a coarse meal texture.",
                    "Transfer the falafel mixture to a bowl, cover it, and refrigerate for at least 1 hour or overnight.",
                    "After chilling, stir in baking powder and sesame seeds.",
                    "Scoop the mixture into golf ball-sized balls or shape into small patties.",
                    "Do not flatten the patties too much so they stay fluffy when cooked.",
                    "Heat oil over medium-high heat until it gently bubbles.",
                    "Fry one falafel first to check that the oil temperature is correct.",
                    "Carefully place falafel into the oil using a slotted spoon.",
                    "Fry for 3 to 5 minutes until medium brown and crispy on the outside.",
                    "Do not overcrowd the pan; fry in batches if needed.",
                    "Serve warm as a meal, snack, or inside pita with toppings."
                },
                ImagePath = "falafel.jpg",
                Region = "Middle East",
                CulturalBackground = "A popular Egyptian and Middle Eastern dish traditionally made with soaked dried chickpeas, fresh herbs, and spices"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Thukpa",
                Country = "Nepal",
                Description = "Warm Nepali noodle soup made with vegetables, spices, chowmein noodles, and flavorful broth.",
                Ingredients = new List<string>
                {
                    "Onion","Ginger garlic paste","Tomato puree","Carrot","Capsicum","Shredded cabbage","Green onion","Garam masala","Red chilli powder",
                    "Turmeric","Peppercorns","Timmur or schezwan pepper","Maida flour","Salt","Vegetable oil","Water","Chowmein noodles","Lemon","Coriander leaves"
                },
                Steps = new List<string>
                {
                    "Heat a kadhai or large pot and add vegetable oil.",
                    "Once the oil is hot, fry the chopped onion until lightly golden.",
                    "Add ginger garlic paste and cook on medium heat until the raw garlic smell goes away.",
                    "Add tomato puree, salt, garam masala, red chilli powder, and turmeric.",
                    "Cook the tomato and spice mixture for about 5 minutes on medium heat.",
                    "Add carrot, capsicum, cabbage, and green onion.",
                    "Cook the vegetables for 3 to 4 minutes until lightly softened.",
                    "Stir in the maida flour and cook for about 30 seconds.",
                    "Add water and check the seasoning.",
                    "Let the soup simmer on low heat for about 20 minutes.",
                    "Finish the broth with crushed peppercorns and timmur.",
                    "Cook the chowmein noodles until about 90 percent done, then drain the water.",
                    "Drizzle a little oil over the noodles and let them rest.",
                    "Place noodles into a bowl.",
                    "Pour the hot broth over the noodles.",
                    "Garnish with sliced onion, lemon, coriander leaves, and green onion.",
                    "Serve hot."
                },
                ImagePath = "thukpa.jpg",
                Region = "Himalayan Region",
                CulturalBackground = "A popular Nepali noodle soup, especially enjoyed in colder regions, made with warm broth, vegetables, spices, and noodles"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Laphing",
                Country = "Nepal",
                Description = "Spicy cold Tibetan-Nepali street food made with steamed starch sheets, chili oil sauce, gluten pieces, and optional instant noodles.",
                Ingredients = new List<string>
                {
                    "White rice flour or maida","Water","Salt","Red chili powder or crushed Thai chili","Oil","Olive oil optional","Roasted sesame seeds","Spring onion",
                    "Garlic","Ginger","Light soy sauce","Dark soy sauce","Bay leaves","Szechuan pepper or timur","Cinnamon sticks","Dill seeds","Vinegar","Wai Wai optional","Yeast or baking powder optional"
                },
                Steps = new List<string>
                {
                    "Add flour and salt to a large bowl.",
                    "Slowly add water and knead the mixture into a dough.",
                    "Cover the dough and let it rest for 1 to 2 hours.",
                    "Pour water over the rested dough until it is fully covered.",
                    "Mash the dough by hand until the starch comes out and the gluten separates.",
                    "Strain the mixture through a sieve to separate the gluten from the milky starch water.",
                    "Set the milky starch water aside and let it rest for 6 to 7 hours or overnight.",
                    "Wash the gluten with clean water 2 to 3 times until the water runs clear.",
                    "Steam the gluten for about 15 minutes, then slice it into small pieces and set aside.",
                    "After the starch water rests, carefully pour off the clear water from the top.",
                    "Stir the remaining thick starch batter well.",
                    "Add turmeric powder or food color if using and mix well.",
                    "Lightly oil a plate or shallow bowl.",
                    "Pour one scoop of starch batter onto the plate.",
                    "Place the plate into a hot steamer and steam for 2 to 3 minutes, until bubbles appear.",
                    "Repeat the steaming process with the remaining batter.",
                    "For the sauce, roast the sesame seeds and prepare the chili powder, garlic, and ginger.",
                    "Heat oil in a pan with bay leaves, timur, dill seeds, and cinnamon sticks.",
                    "When the spices become fragrant, remove the whole spices from the oil.",
                    "Pour the hot oil over the chili, sesame, garlic, and ginger mixture.",
                    "Add vinegar, light soy sauce, dark soy sauce, and salt to the sauce.",
                    "Spread chili sauce over a laphing sheet.",
                    "Place sliced gluten on one side.",
                    "Add Wai Wai or instant noodles if using.",
                    "Roll the laphing tightly and cut it into pieces.",
                    "Sprinkle spring onion on top and serve."
                },
                ImagePath = "laphing.jpg",
                Region = "Kathmandu",
                CulturalBackground = "A popular spicy cold street food in Nepal, especially among Tibetan and Nepali communities, often served with chili oil, gluten pieces, and spring onion"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Pizza",
                Country = "Italy",
                Description = "Homemade Italian-style pizza made with fresh pizza dough using flour, yeast, olive oil, salt, and warm water.",
                Ingredients = new List<string>
                {
                    "Tipo 00 flour or all-purpose flour","Instant or active dry yeast","Kosher salt","Warm water","Olive oil",
                    "Extra flour for kneading","Extra olive oil for coating dough","Cornmeal or semolina flour for dusting","Pizza toppings of choice"
                },
                Steps = new List<string>
                {
                    "Combine flour, salt, and yeast in a bowl or stand mixer bowl.",
                    "Add warm water and olive oil.",
                    "Stir until a rough, raggy dough forms.",
                    "Turn the dough out onto a floured surface.",
                    "Knead the dough by pushing with the base of your palm and reforming it into a ball.",
                    "Continue kneading for about 8 minutes until the dough feels smooth, stretchy, and pillowy.",
                    "If the dough is too sticky, add a small amount of flour while kneading.",
                    "Divide the dough into 3 equal pieces.",
                    "Shape each piece into a ball by gently folding the dough under itself.",
                    "Place each dough ball on a floured surface.",
                    "Dab each dough ball with a little olive oil to keep it moist.",
                    "Cover the dough balls with a damp towel.",
                    "Let them rise until doubled in size, about 45 minutes to 1 hour.",
                    "Use the dough immediately or refrigerate it in sealed containers for 2 to 3 days for better flavor.",
                    "If using refrigerated dough, let it come to room temperature for 30 to 45 minutes before stretching.",
                    "Preheat the oven to 500F with a pizza stone if using one.",
                    "Dust a pizza peel or baking sheet with cornmeal or semolina flour.",
                    "Press and stretch the dough into a circle.",
                    "Add pizza toppings of choice.",
                    "Bake for about 5 to 7 minutes, or until the crust is cooked and golden.",
                    "Slice and serve hot."
                },
                ImagePath = "pizza.jpg",
                Region = "Naples",
                CulturalBackground = "A famous Italian dish known worldwide, traditionally made with simple dough and baked at high heat for a crisp, chewy crust"
            });

            AllRecipes.Add(new CountryRecipe
            {
                Name = "Macarons",
                Country = "France",
                Description = "Delicate French sandwich cookies made with almond flour, egg whites, superfine sugar, confectioners’ sugar, and a sweet filling.",
                Ingredients = new List<string>
                {
                    "Egg whites","Cream of tartar","Vanilla, almond, coconut, or other extract optional","Superfine sugar or caster sugar",
                    "Gel food coloring optional","Almond flour","Confectioners’ sugar","Desired macaron filling"
                },
                Steps = new List<string>
                {
                    "Wipe a large glass or metal mixing bowl with lemon juice or vinegar.",
                    "Add egg whites to the bowl, cover, and refrigerate for 24 hours.",
                    "Bring the egg whites to room temperature before using.",
                    "Line 3 large baking sheets with silicone baking mats or parchment paper.",
                    "Add cream of tartar and extract, if using, to the egg whites.",
                    "Beat the egg whites on medium speed until very soft peaks form.",
                    "Add the superfine sugar in three parts while beating.",
                    "Continue beating until stiff glossy peaks form.",
                    "Gently fold in gel food coloring if using.",
                    "Sift almond flour and confectioners’ sugar together into a large bowl.",
                    "Slowly fold the beaten egg whites into the almond flour mixture in 3 separate additions.",
                    "Continue folding until the batter reaches a honey-like consistency.",
                    "Test the batter by dropping it from the spatula in a figure 8 shape.",
                    "Spoon the batter into a piping bag fitted with a medium round piping tip.",
                    "Pipe 1.5 to 2 inch rounds onto the prepared baking sheets, leaving space between each one.",
                    "Bang the pans gently on the counter to pop air bubbles.",
                    "Use a toothpick to pop any remaining air bubbles.",
                    "Let the piped macarons sit at room temperature for 30 to 60 minutes until the tops are dry and no longer tacky.",
                    "Preheat the oven to 325F or 163C.",
                    "Bake the macarons for about 13 minutes, until they form feet and do not wobble when lightly touched.",
                    "Let the shells cool on the baking sheet for 15 minutes.",
                    "Transfer the shells to a cooling rack and let them cool completely.",
                    "Fill the cooled shells with the desired macaron filling.",
                    "Sandwich the shells together.",
                    "Serve right away or refrigerate for 12 to 24 hours to let the flavors mature."
                },
                ImagePath = "macarons.jpg",
                Region = "France",
                CulturalBackground = "A classic French dessert known for its crisp shell, chewy center, delicate texture, and colorful fillings"
            });
        }


    }
}